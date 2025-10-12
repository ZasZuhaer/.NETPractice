namespace ERSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class typefix : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Events", "name", c => c.String(nullable: false, maxLength: 8000, unicode: false));
            AlterColumn("dbo.Students", "name", c => c.String(nullable: false, maxLength: 8000, unicode: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "name", c => c.String());
            AlterColumn("dbo.Events", "name", c => c.String());
        }
    }
}
