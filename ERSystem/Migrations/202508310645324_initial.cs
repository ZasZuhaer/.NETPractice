namespace ERSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(),
                        no_of_regs = c.Int(nullable: false),
                        available_regs = c.Int(nullable: false),
                        Registration_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Registrations", t => t.Registration_id)
                .Index(t => t.Registration_id);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        name = c.String(),
                        r_id = c.Int(nullable: false),
                        Event_id = c.Int(),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Events", t => t.Event_id)
                .Index(t => t.Event_id);
            
            CreateTable(
                "dbo.Registrations",
                c => new
                    {
                        id = c.Int(nullable: false, identity: true),
                        s_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.id)
                .ForeignKey("dbo.Students", t => t.s_id, cascadeDelete: true)
                .Index(t => t.s_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Registrations", "s_id", "dbo.Students");
            DropForeignKey("dbo.Events", "Registration_id", "dbo.Registrations");
            DropForeignKey("dbo.Students", "Event_id", "dbo.Events");
            DropIndex("dbo.Registrations", new[] { "s_id" });
            DropIndex("dbo.Students", new[] { "Event_id" });
            DropIndex("dbo.Events", new[] { "Registration_id" });
            DropTable("dbo.Registrations");
            DropTable("dbo.Students");
            DropTable("dbo.Events");
        }
    }
}
