namespace Data.Objects {
    public class Admin {
        public int IdAdmin { get; }
        public bool IsActive { get; }
        public int IdInstitution { get; }

        public Admin(int idAdmin, bool isActive, int idInstitution) {
            IdAdmin = idAdmin;
            IsActive = isActive;
            IdInstitution = idInstitution;
        }

        public override string ToString() => $"IdAdmin: {IdAdmin}, IsActive: {IsActive}, IdInstitution: {IdInstitution}";
    }
}