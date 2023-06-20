namespace Data.Objects {
    public class Admin {
        public readonly int IdAdmin;
        public readonly bool IsActive;
        public readonly int IdInstitution;

        public Admin(int idAdmin, bool isActive, int idInstitution) {
            IdAdmin = idAdmin;
            IsActive = isActive;
            IdInstitution = idInstitution;
        }
    }
}