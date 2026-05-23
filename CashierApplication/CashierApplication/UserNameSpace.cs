using System;

namespace UserAccountNamespace
{
    public class UserAccount
    {
        protected string full_name, user_name, user_password;
        public UserAccount(string name, string uName, string password)
        {
            this.full_name = name; this.user_name = uName; this.user_password = password;
        }
        public virtual bool validateLogin(string uName, string password) => (this.user_name == uName && this.user_password == password);
        public string getFullName() => this.full_name;
    }

    public class Cashier : UserAccount
    {
        private string department;
        public Cashier(string name, string dept, string u, string p) : base(name, u, p) { this.department = dept; }
        public override bool validateLogin(string u, string p) => base.validateLogin(u, p);
        public string getDepartment() => this.department;
    }
}