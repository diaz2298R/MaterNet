using System;
using MasterNet.Application.Interfaces;
using MasterNet.Domain;
using MasterNet.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MasterNet.Application.Cursos.CursoReporteExcel;

public class CursoReporteExcelQuery
{
    public record CursoReporteExcelQueryRequest : IRequest<MemoryStream>;

    internal class CursoReporteExcelQueryHandler 
    : IRequestHandler<CursoReporteExcelQueryRequest, MemoryStream>
    {
        private readonly MasteNetDbContext _context;
        private readonly IReportService<Curso> reportService;

        public CursoReporteExcelQueryHandler(MasteNetDbContext context, IReportService<Curso> reportService)
        {
            _context = context;
            this.reportService = reportService;
        }

        public async Task<MemoryStream> Handle(
            CursoReporteExcelQueryRequest request, 
            CancellationToken cancellationToken
            )

        {
           var cursos = await _context.Cursos!.Take(10).Skip(0).ToListAsync();

           return await reportService.Getcsv(cursos);
        }
    }

}
