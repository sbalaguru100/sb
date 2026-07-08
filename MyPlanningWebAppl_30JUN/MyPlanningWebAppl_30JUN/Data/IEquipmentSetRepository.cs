using MyPlanningWebAppl_30JUN.Models;

namespace MyPlanningWebAppl_30JUN.Data;

public interface IEquipmentSetRepository
{
    Task<(IReadOnlyList<EquipmentSetDefinitionRow> Rows, int TotalCount)> SearchAsync(
        EquipmentSetSearchCriteria criteria,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<EquipmentMasterInputModel?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    Task<long> CreateAsync(EquipmentMasterInputModel input, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(EquipmentMasterInputModel input, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetPlantLovAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetDepartmentClassLovAsync(string? plant, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetResourceLovAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetEquipmentSetLovAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetHeadEquipmentLovAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GetMoldEquipmentLovAsync(CancellationToken cancellationToken = default);
}
