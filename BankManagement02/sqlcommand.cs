namespace BankManagement02
{
    internal class sqlcommand
    {
        private string v;

        public sqlcommand(string v)
        {
            this.v = v;
        }

        public sqlcommand(string v, string v1) : this(v)
        {
            V1 = v1;
        }

        public sqlcommand(string v, string v1, SqlConnection con) : this(v)
        {
        }

        public string V1 { get; }
    }
}