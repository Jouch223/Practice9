namespace UniversityManagement.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateValidationRules : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Students", "Address", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "Address", c => c.String(maxLength: 200));
        }
    }
}
