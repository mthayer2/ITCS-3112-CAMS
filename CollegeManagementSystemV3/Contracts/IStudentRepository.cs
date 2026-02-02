using CollegeManagementSystemV3.Domain;
namespace CollegeManagementSystemV3.Repository;

/// <summary>
/// Provides CRUD operations for storing and retrieving <see cref="Student"/> objects.
/// </summary>
public interface IStudentRepository
{
    /// <summary>
    /// Adds a new student to the repository.
    /// </summary>
    /// <param name="student">The student to add.</param>
    /// <remarks>
    /// Preconditions:
    /// - <paramref name="student"/> is not null.
    /// - A student with the same ID does not already exist in the repository.
    ///
    /// Postconditions:
    /// - The student can be retrieved by their ID after being added.
    /// </remarks>
    void Add(Student student);

    /// <summary>
    /// Removes a student from the repository by ID.
    /// </summary>
    /// <param name="studentId">The ID of the student to remove.</param>
    /// <returns>True if a student was removed; otherwise false.</returns>
    /// <remarks>
    /// Preconditions:
    /// - <paramref name="studentId"/> is a positive integer.
    ///
    /// Postconditions:
    /// - If the student existed, it is no longer stored in the repository.
    /// </remarks>
    bool Remove(int studentId);

    /// <summary>
    /// Updates an existing student record.
    /// </summary>
    /// <param name="student">The student with updated values.</param>
    /// <returns>True if the student was updated; otherwise false.</returns>
    /// <remarks>
    /// Preconditions:
    /// - <paramref name="student"/> is not null.
    /// - The student must already exist in the repository.
    ///
    /// Postconditions:
    /// - If the student existed, the stored record matches the updated student data.
    /// </remarks>
    bool Update(Student student);

    /// <summary>
    /// Gets a student by their ID.
    /// </summary>
    /// <param name="studentId">The student ID.</param>
    /// <returns>The student if found; otherwise null.</returns>
    /// <remarks>
    /// Preconditions:
    /// - <paramref name="studentId"/> is a positive integer.
    ///
    /// Postconditions:
    /// - Returns the matching student if it exists; otherwise returns null.
    /// </remarks>
    Student GetById(int studentId);

    /// <summary>
    /// Gets all students in the repository.
    /// </summary>
    /// <returns>Enumerable of students.</returns>
    /// <remarks>
    /// Preconditions:
    /// - None.
    ///
    /// Postconditions:
    /// - Returns a sequence containing all students currently stored.
    /// </remarks>
    IEnumerable<Student> GetAll();
}
