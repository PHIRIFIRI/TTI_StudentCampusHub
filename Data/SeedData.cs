using TTI_StudentCampusHub.Models;


namespace TTI_StudentCampusHub.Data
{

    /// This helps us to seed the database with some initial data for testing and development purposes.
    ///  it allows us to populate the StudentProgress table with some sample records when the application starts, 
    ///  so we can see how the progress tracking works without having to manually add data through the UI first.
    /// 
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            // Only seed if the table is empty — this help us to prevents duplicates
            if (db.StudentProgresses.Any()) return;

            db.StudentProgresses.AddRange(
                new StudentProgress
                {
                    StudentName = "Thabang Serumo",
                    StudentNumber = "2021045678",
                    BursaryAmount = 85000,
                    CVWriting = true,
                    InterviewPrep = true    // 50% progress 
                    //this student has completed 2 out of the 4 modules,
                    //so their progress is 50%.
                    //The CVWriting and InterviewPrep properties are set to true,
                    //indicating that they have completed those modules,
                    //while ExcelBasics and FinancialLiteracy are false by default,
                    //indicating that they have not completed those yet.
                },
                new StudentProgress
                {
                    StudentName = "Duduzile Nkosi",
                    StudentNumber = "2022011234",
                    BursaryAmount = 38000,
                    CVWriting = true    // 25% progress
                },
                new StudentProgress
                {
                    StudentName = "Bonolo Phiri",
                    StudentNumber = "2020089012",
                    BursaryAmount = 52000,
                    CVWriting = true,
                    InterviewPrep = true,
                    ExcelBasics = true,
                    FinancialLiteracy = true // 100% progress
                },
                new StudentProgress
                {
                    StudentName = "Pruudence  Mahlangu",
                    StudentNumber = "2023007890",
                    BursaryAmount = 41000,
                    CVWriting = true,
                    InterviewPrep = true,
                    ExcelBasics = true    // 75% progress
                }
            );
            db.SaveChanges(); //This will actually write the changes to the database,
                              //inserting the new records into the StudentProgresses table.
        }
    }
}
