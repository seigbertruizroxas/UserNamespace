using System;
using UserNamespace;

Administrator admin = new Administrator("Seigbert101", "admin01", "Seig123");

Console.WriteLine("--- TESTING LOGIN ---");
bool isSuccess = admin.verifyLogin("Seigbert101", "Seig123");
Console.WriteLine("Login status: " + isSuccess);

Console.WriteLine("\n--- TESTING POLYMORPHISM ---");
admin.updatePassword("NewPassword2026");

Console.WriteLine("\n--- TESTING ADMIN METHOD ---");
admin.updateAdminName("Seigbert");

Console.ReadLine();


namespace UserNamespace
{
    
    public class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string pass)
        {
            this.user_id = id;
            this.user_password = pass;
        }

        public bool verifyLogin(string id, string pass)
        {
            return this.user_id.Equals(id) && this.user_password.Equals(pass);
        }

        public virtual void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
            Console.WriteLine("User password updated successfully.");
        }
    }

    
    public class Administrator : User
    {
        private string admin_name;

        public Administrator(string name, string id, string pass) : base(id, pass)
        {
            this.admin_name = name;
        }

        public override void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
            Console.WriteLine("Administrator password updated successfully.");
        }

        public void updateAdminName(string name)
        {
            this.admin_name = name;
            Console.WriteLine("Admin name updated to: " + this.admin_name);
        }
    }
}