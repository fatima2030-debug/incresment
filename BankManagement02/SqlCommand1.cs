namespace BankManagement02
{
    internal class SqlCommand
    {
        public SqlCommand(string v)
        {
        }

        public SqlCommand(object value, SqlConnection con)
        {
        }

        public SqlCommand(string v, object con) : this(v)
        {
        }

        public object Parameters { get; internal set; }
    }
}