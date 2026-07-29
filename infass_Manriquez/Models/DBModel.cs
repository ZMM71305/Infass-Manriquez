namespace infass_Manriquez.Models
{
    public class DBModel
    {
        // Shared in-memory "table" of users
        public static List<User> Users { get; set; } = new List<User>();

        // INSERT QUERY
        public string Insert(string[] question, object[] answer, string tb)
        {
            string questionList = "";
            string answerList = "";
            for (int i = 0; i < question.Length; i++)
            {
                questionList += question[i];
                if (i < question.Length - 1)
                    questionList += ", ";
            }
            for (int i = 0; i < answer.Length; i++)
            {
                answerList += "'" + answer[i].ToString() + "'";
                if (i < answer.Length - 1)
                    answerList += ", ";
            }
            return "INSERT INTO " + tb +
                   " (" + questionList + ")" +
                   " VALUES (" + answerList + ");";
        }

        // VIEW ALL
        public string ViewAll(string tbname)
        {
            return "SELECT * FROM " + tbname + ";";
        }
    }
}