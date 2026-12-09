namespace MvcOnlineTicariOtomasyon.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mig1 : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Giders", newName: "Giderlers");
            CreateTable(
                "dbo.KargoDetays",
                c => new
                    {
                        KargoDetayID = c.Int(nullable: false, identity: true),
                        Aciklama = c.String(maxLength: 300, unicode: false),
                        TakipKodu = c.String(maxLength: 10, unicode: false),
                        Personel = c.String(maxLength: 20, unicode: false),
                        Alici = c.String(maxLength: 20, unicode: false),
                        Tarih = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.KargoDetayID);
            
            CreateTable(
                "dbo.KargoTakips",
                c => new
                    {
                        KargoTakipID = c.Int(nullable: false, identity: true),
                        TakipKodu = c.String(maxLength: 10, unicode: false),
                        Aciklama = c.String(maxLength: 100, unicode: false),
                        TarihZaman = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.KargoTakipID);
            
            CreateTable(
                "dbo.Mesajlars",
                c => new
                    {
                        MesajID = c.Int(nullable: false, identity: true),
                        Gonderici = c.String(maxLength: 50, unicode: false),
                        Alici = c.String(maxLength: 50, unicode: false),
                        Konu = c.String(maxLength: 50, unicode: false),
                        İcerik = c.String(maxLength: 2000, unicode: false),
                        Tarih = c.DateTime(nullable: false, storeType: "smalldatetime"),
                    })
                .PrimaryKey(t => t.MesajID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Mesajlars");
            DropTable("dbo.KargoTakips");
            DropTable("dbo.KargoDetays");
            RenameTable(name: "dbo.Giderlers", newName: "Giders");
        }
    }
}
