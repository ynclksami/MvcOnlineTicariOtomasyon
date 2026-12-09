namespace MvcOnlineTicariOtomasyon.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mig3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Mesajlars", "Etiket", c => c.String(maxLength: 50, unicode: false));
            AddColumn("dbo.Mesajlars", "Durum", c => c.Byte(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Mesajlars", "Durum");
            DropColumn("dbo.Mesajlars", "Etiket");
        }
    }
}
