namespace MvcOnlineTicariOtomasyon.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mig2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Admins", "AdminGorsel", c => c.String(maxLength: 250, unicode: false));
            AddColumn("dbo.Carilers", "CariGorsel", c => c.String(maxLength: 250, unicode: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Carilers", "CariGorsel");
            DropColumn("dbo.Admins", "AdminGorsel");
        }
    }
}
