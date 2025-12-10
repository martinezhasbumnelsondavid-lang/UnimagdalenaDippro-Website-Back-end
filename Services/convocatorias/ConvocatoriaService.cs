using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

public class ConvocatoriaService : IConvocatoriaService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        // Pasos predefinidos para GEDOPRAC
        private static readonly List<string> GEDOPRAC_STEPS = new()
        {
            "Ingresar a GEDOPRAC con usuario institucional",
            "Completar perfil profesional con información actualizada",
            "Postularse a la convocatoria específica dentro de la plataforma",
            "Cargar documentos requeridos (Ej: Hoja de vida, notas)",
            "Esperar la notificación del proceso de selección por parte de la OPPP"
        };

        // Pasos predefinidos para Empresa
        private static readonly List<string> EMPRESA_STEPS = new()
        {
            "Visitar el enlace de postulación provisto por la empresa",
            "Crear o iniciar sesión en su plataforma de reclutamiento",
            "Llenar el formulario de aplicación o enviar CV/documentos solicitados",
            "Confirmar el envío de la postulación y estar atento al correo"
        };

        // Pasos predefinidos para Hoja de Vida
        private static readonly List<string> HOJA_VIDA_STEPS = new()
        {
            "Ingresar nombre completo del estudiante",
            "Ingresar código institucional o número de identificación",
            "Subir hoja de vida en formato PDF o Word",
            "Revisar la información ingresada",
            "Enviar la postulación",
            "Esperar confirmación y seguimiento por parte de la OPPP"
        };

        public ConvocatoriaService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<ConvocatoriaResponseDTO>> GetAllAsync()
        {
            // Actualizar automáticamente las convocatorias vencidas antes de devolverlas
            await UpdateExpiredConvocatoriasAsync();

            var convocatorias = await _context.Convocatorias
                .AsNoTracking()
                .Include(c => c.Company)
                .Include(c => c.Requirements)
                .Include(c => c.Actividades)
                .Include(c => c.RequisitosVacante)
                .Include(c => c.PasosPostulacion)
                .Include(c => c.ConvocatoriaProgramas)
                    .ThenInclude(cp => cp.ProgramaRequerido)
                        .ThenInclude(pr => pr.Faculty)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return _mapper.Map<List<ConvocatoriaResponseDTO>>(convocatorias);
        }

        public async Task<ConvocatoriaResponseDTO?> GetByIdAsync(int id)
        {
            var convocatoria = await _context.Convocatorias
                .AsNoTracking()
                .Include(c => c.Company)
                .Include(c => c.Requirements)
                .Include(c => c.Actividades)
                .Include(c => c.RequisitosVacante)
                .Include(c => c.PasosPostulacion)
                .Include(c => c.ConvocatoriaProgramas)
                    .ThenInclude(cp => cp.ProgramaRequerido)
                        .ThenInclude(pr => pr.Faculty)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (convocatoria == null)
                return null;

            return _mapper.Map<ConvocatoriaResponseDTO>(convocatoria);
        }

        public async Task<ConvocatoriaResponseDTO> CreateAsync(ConvocatoriaCreateDTO dto)
        {
            var company = await _context.Companies.FindAsync(dto.CompanyId);
            if (company == null)
                throw new Exception("La compañía no existe.");
            
            if (dto.ProgramaRequeridoIds != null && dto.ProgramaRequeridoIds.Any())
            {
                var programasExistentes = await _context.ProgramasRequeridos
                    .Where(p => dto.ProgramaRequeridoIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToListAsync();

                var programasNoExistentes = dto.ProgramaRequeridoIds.Except(programasExistentes).ToList();
                if (programasNoExistentes.Any())
                    throw new Exception($"Los siguientes programas no existen: {string.Join(", ", programasNoExistentes)}");
            }

            var convocatoria = _mapper.Map<Convocatoria>(dto);

            _context.Convocatorias.Add(convocatoria);
            await _context.SaveChangesAsync();
            
            if (dto.ProgramaRequeridoIds != null && dto.ProgramaRequeridoIds.Any())
            {
                foreach (var programaId in dto.ProgramaRequeridoIds)
                {
                    convocatoria.ConvocatoriaProgramas.Add(new ConvocatoriaProgramaRequerido
                    {
                        ConvocatoriaId = convocatoria.Id,
                        ProgramaRequeridoId = programaId
                    });
                }
            }
            
            GeneratePasosPostulacion(convocatoria, dto.TipoPostulacion);
            await _context.SaveChangesAsync();
            
            await _context.Entry(convocatoria)
                .Reference(c => c.Company)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.Requirements)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.Actividades)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.RequisitosVacante)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.PasosPostulacion)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.ConvocatoriaProgramas)
                .LoadAsync();
            foreach (var cp in convocatoria.ConvocatoriaProgramas)
            {
                await _context.Entry(cp)
                    .Reference(cp => cp.ProgramaRequerido)
                    .LoadAsync();
            }

            return _mapper.Map<ConvocatoriaResponseDTO>(convocatoria);
        }

        public async Task<ConvocatoriaResponseDTO> UpdateAsync(int id, ConvocatoriaUpdateDTO dto)
        {
            var convocatoria = await _context.Convocatorias
                .Include(c => c.Requirements)
                .Include(c => c.Actividades)
                .Include(c => c.RequisitosVacante)
                .Include(c => c.PasosPostulacion)
                .Include(c => c.ConvocatoriaProgramas)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (convocatoria == null)
                throw new Exception("Convocatoria no encontrada.");
            
            var company = await _context.Companies.FindAsync(dto.CompanyId);
            if (company == null)
                throw new Exception("La compañía no existe.");
            
            if (dto.ProgramaRequeridoIds != null && dto.ProgramaRequeridoIds.Any())
            {
                var programasExistentes = await _context.ProgramasRequeridos
                    .Where(p => dto.ProgramaRequeridoIds.Contains(p.Id))
                    .Select(p => p.Id)
                    .ToListAsync();

                var programasNoExistentes = dto.ProgramaRequeridoIds.Except(programasExistentes).ToList();
                if (programasNoExistentes.Any())
                    throw new Exception($"Los siguientes programas no existen: {string.Join(", ", programasNoExistentes)}");
            }
            
            var tipoPostulacionAnterior = convocatoria.TipoPostulacion;
            
            convocatoria.Title = dto.Title;
            convocatoria.CompanyId = dto.CompanyId;
            convocatoria.Type = dto.Type;
            convocatoria.Status = dto.Status;
            convocatoria.StartDate = dto.StartDate;
            convocatoria.EndDate = dto.EndDate;
            convocatoria.Location = dto.Location;
            convocatoria.Vacancies = dto.Vacancies;
            convocatoria.Description = dto.Description;
            convocatoria.Modality = dto.Modality;
            convocatoria.Duration = dto.Duration;
            convocatoria.ModalidadVinculacion = dto.ModalidadVinculacion;
            convocatoria.RemuneracionEconomica = dto.RemuneracionEconomica;
            convocatoria.PerfilProfesionalRequerido = dto.PerfilProfesionalRequerido;
            convocatoria.ModalidadTrabajo = dto.ModalidadTrabajo;
            convocatoria.TipoPostulacion = dto.TipoPostulacion;
            convocatoria.EnlacePostulacion = dto.EnlacePostulacion;
            convocatoria.PerfilVacante = dto.PerfilVacante;
            convocatoria.Urgency = dto.Urgency;
            convocatoria.Featured = dto.Featured;
            convocatoria.UpdatedAt = DateTime.UtcNow;
            
            convocatoria.Requirements.Clear();
            foreach (var reqDto in dto.Requirements)
            {
                convocatoria.Requirements.Add(_mapper.Map<ConvocatoriaRequirement>(reqDto));
            }
            
            convocatoria.Actividades.Clear();
            foreach (var actDto in dto.Actividades)
            {
                convocatoria.Actividades.Add(_mapper.Map<ConvocatoriaActividad>(actDto));
            }
            
            convocatoria.RequisitosVacante.Clear();
            foreach (var reqDto in dto.RequisitosVacante)
            {
                convocatoria.RequisitosVacante.Add(_mapper.Map<ConvocatoriaRequisitoVacante>(reqDto));
            }
            
            convocatoria.ConvocatoriaProgramas.Clear();
            if (dto.ProgramaRequeridoIds != null && dto.ProgramaRequeridoIds.Any())
            {
                foreach (var programaId in dto.ProgramaRequeridoIds)
                {
                    convocatoria.ConvocatoriaProgramas.Add(new ConvocatoriaProgramaRequerido
                    {
                        ConvocatoriaId = convocatoria.Id,
                        ProgramaRequeridoId = programaId
                    });
                }
            }

            // Regenerar pasos de postulación si cambió el tipo de postulación
            if (tipoPostulacionAnterior != dto.TipoPostulacion)
            {
                convocatoria.PasosPostulacion.Clear();
                GeneratePasosPostulacion(convocatoria, dto.TipoPostulacion);
            }

            await _context.SaveChangesAsync();
            
            await _context.Entry(convocatoria)
                .Reference(c => c.Company)
                .LoadAsync();
            await _context.Entry(convocatoria)
                .Collection(c => c.ConvocatoriaProgramas)
                .LoadAsync();
            foreach (var cp in convocatoria.ConvocatoriaProgramas)
            {
                await _context.Entry(cp)
                    .Reference(cp => cp.ProgramaRequerido)
                    .LoadAsync();
            }

            return _mapper.Map<ConvocatoriaResponseDTO>(convocatoria);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var convocatoria = await _context.Convocatorias.FindAsync(id);

            if (convocatoria == null)
                return false;

            _context.Convocatorias.Remove(convocatoria);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> UpdateExpiredConvocatoriasAsync()
        {
            var today = DateTime.UtcNow.Date;
            
            var expiredConvocatorias = await _context.Convocatorias
                .Where(c => c.Status == "Activa" && c.EndDate.Date < today)
                .ToListAsync();

            int updatedCount = 0;
            
            foreach (var convocatoria in expiredConvocatorias)
            {
                convocatoria.Status = "Cerrada";
                convocatoria.UpdatedAt = DateTime.UtcNow;
                updatedCount++;
            }

            if (updatedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return updatedCount;
        }

        private void GeneratePasosPostulacion(Convocatoria convocatoria, string tipoPostulacion)
        {
            List<string> steps;
            var tipoUpper = tipoPostulacion.ToUpper();
            
            if (tipoUpper == "GEDOPRAC")
            {
                steps = GEDOPRAC_STEPS;
            }
            else if (tipoUpper == "EMPRESA")
            {
                steps = EMPRESA_STEPS;
            }
            else if (tipoUpper == "HOJA DE VIDA" || tipoUpper == "HOJADEVIDA" || (tipoUpper.Contains("HOJA") && tipoUpper.Contains("VIDA")))
            {
                steps = HOJA_VIDA_STEPS;
            }
            else
            {
                steps = EMPRESA_STEPS;
            }

            int order = 1;
            foreach (var step in steps)
            {
                convocatoria.PasosPostulacion.Add(new ConvocatoriaPasoPostulacion
                {
                    Description = step,
                    Order = order++,
                    ConvocatoriaId = convocatoria.Id
                });
            }
        }
    }

