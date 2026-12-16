using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces;

public interface ITestRepository
{
    Task<IEnumerable<TestDto>> GetAllAsync(bool? isPublic, List<int> groupIds, List<int> studentIds);
    Task<IEnumerable<TestDto>> GetAllForStudent(int studentId);
    Task<TestDto> GetByIdAsync(int id);
    Task<int> CreateAsync(TestDto testDto);
    Task UpdateAsync(TestDto testDto);
    Task DeleteAsync(int id);
    Task<IEnumerable<TestDto>> GetTopRecentAsync(int count = 5);

    Task<IEnumerable<object>> GetTestCountByTypeAsync();
    Task<IEnumerable<object>> GetCourseStatsAsync();
    Task<IEnumerable<object>> GetDirectionAveragesAsync();
    Task<IEnumerable<object>> GetTestTimelineByPublicAsync();
    Task<IEnumerable<object>> GetTopGroupsByTestCountAsync(int top = 10);
    Task<TestDto?> GetByIdForStudentAsync(int testId, int studentId);
}