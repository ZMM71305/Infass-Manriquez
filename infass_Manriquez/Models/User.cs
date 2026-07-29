namespace infass_Manriquez.Models
{
    public class User
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string TableName;
        public string[] Fields;
        public string[] Values;
        public string _query;

        public string Insert(
            string tableName,
            string[] fields,
            string[] values
        )
        {
            TableName = tableName;
            Fields = fields;
            Values = values;

            _query = "INSERT INTO " + TableName + "\n";

            string columns = "(";
            for (int i = 0; i < Fields.Length; i++)
            {
                columns = columns + Fields[i];
                if (i < Fields.Length - 1)
                {
                    columns = columns + ", ";
                }
            }
            columns = columns + ")";

            string vals = "(";
            for (int i = 0; i < Values.Length; i++)
            {
                int number;
                bool isInteger = int.TryParse(Values[i], out number);

                if (isInteger)
                {
                    vals = vals + number;
                }
                else
                {
                    vals = vals + "'" + Values[i] + "'";
                }

                if (i < Values.Length - 1)
                {
                    vals = vals + ", ";
                }
            }
            vals = vals + ")";

            _query = _query + columns + "\n" + "VALUES" + "\n" + vals;

            return _query;
        }

        public string View(string tableName)
        {
            TableName = tableName;

            _query = "SELECT * FROM " + TableName;

            return _query;
        }

        public string Update(
            string tableName,
            string[] fields,
            string[] values,
            string whereField,
            string whereValue
        )
        {
            TableName = tableName;
            Fields = fields;
            Values = values;

            _query = "UPDATE " + TableName + "\nSET\n";

            for (int i = 0; i < Fields.Length; i++)
            {
                int number;
                bool isInteger = int.TryParse(Values[i], out number);

                if (isInteger)
                {
                    _query = _query + Fields[i] + "=" + number;
                }
                else
                {
                    _query = _query + Fields[i] + "='" + Values[i] + "'";
                }

                if (i < Fields.Length - 1)
                {
                    _query = _query + ",\n";
                }
            }

            _query = _query + "\nWHERE " + whereField + "=";

            int whereNumber;
            bool whereIsInteger = int.TryParse(whereValue, out whereNumber);

            if (whereIsInteger)
            {
                _query = _query + whereNumber;
            }
            else
            {
                _query = _query + "'" + whereValue + "'";
            }

            return _query;
        }

        public string Delete(
            string tableName,
            string whereField,
            string whereValue
        )
        {
            TableName = tableName;

            _query = "DELETE FROM " + TableName + "\nWHERE " + whereField + "=";

            int number;
            bool isInteger = int.TryParse(whereValue, out number);

            if (isInteger)
            {
                _query = _query + number;
            }
            else
            {
                _query = _query + "'" + whereValue + "'";
            }

            return _query;
        }
    }
}