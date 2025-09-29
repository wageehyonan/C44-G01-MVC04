global using IKIEA.DL.Models.Departments;


namespace IKIEA.DL.Configurations
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> Dep)
        {
            Dep.Property(p=>p.Id).UseIdentityColumn(10,10);
            Dep.Property(p => p.Name).HasColumnType("varchar(20)");
            Dep.Property(p => p.Code).HasColumnType("varchar(20)");
            //Dep.Property(p=>p.CreatedOn).HasDefaultValue(DateTime.Now);
            //Dep.Property(p => p.LastModifiedOn).HasComputedColumnSql("GetDate()");
        }
    }


}
