namespace TTI_StudentCampusHub.Models
{
    ///This class help us to tracks which skills modules a student has completed.
    public class StudentProgress
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string StudentNumber { get; set; } = string.Empty;
        public decimal BursaryAmount { get; set; }

        // Each module is simply true if it is done or false if not done yet
        public bool CVWriting { get; set; }
        public bool InterviewPrep { get; set; }
        public bool ExcelBasics { get; set; }
        public bool FinancialLiteracy { get; set; }

        /// Calculates 0–100 based on how many modules are ticked.
        /// 4 modules × 25 = 100 when all complete.
        /// it puts all tasks in a list and counts how many are true, then multiplies by 25 to get the percentage.
        /// counts how many modules are completed (true) and multiplies by 25 to get the percentage of progress.
        /// Meaning this will count how many tasks are done and give 25% for each one
        /// (if task 1 completed,25% job is done,if task 2 completed then it adds up to 50% so on..)
        public int ProgressPercent =>
            new[] { CVWriting, InterviewPrep, ExcelBasics, FinancialLiteracy }
                .Count(x => x) * 25;
    }
}