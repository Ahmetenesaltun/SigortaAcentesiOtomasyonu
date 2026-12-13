using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SigortaPro.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Adres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "nchar(11)", fixedLength: true, maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    SifreHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Rol = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "nchar(11)", fixedLength: true, maxLength: 11, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Araclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Plaka = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Marka = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Yil = table.Column<int>(type: "int", nullable: false),
                    AracTipi = table.Column<int>(type: "int", nullable: false),
                    Deger = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Araclar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Araclar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Policeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BitisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Prim = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    Tur = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AracId = table.Column<int>(type: "int", nullable: true),
                    HasarsizlikKademesi = table.Column<int>(type: "int", nullable: true),
                    Metrekare = table.Column<int>(type: "int", nullable: true),
                    BinaYasi = table.Column<int>(type: "int", nullable: true),
                    DepremBolgesi = table.Column<int>(type: "int", nullable: true),
                    SigortaliYasi = table.Column<int>(type: "int", nullable: true),
                    KronikHastalikVarMi = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Policeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Policeler_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Policeler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HasarDosyalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    TahminiTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    YapayZekaOzeti = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    RiskSeviyesi = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HasarDosyalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HasarDosyalari_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PoliceId = table.Column<int>(type: "int", nullable: false),
                    TaksitNo = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    VadeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OdendiMi = table.Column<bool>(type: "bit", nullable: false),
                    OdemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Policeler_PoliceId",
                        column: x => x.PoliceId,
                        principalTable: "Policeler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "Ad", "Adres", "Eposta", "KayitTarihi", "Soyad", "TcKimlikNo", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ayşe", "Kadıköy / İstanbul", "ayse.yilmaz@ornek.com", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Yılmaz", "34567891238", "05321112233" },
                    { 2, "Mehmet", "Çankaya / Ankara", "mehmet.demir@ornek.com", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Demir", "45678912316", "05334445566" },
                    { 3, "Zeynep", "Bornova / İzmir", null, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Çelik", "56789123416", "05427778899" }
                });

            migrationBuilder.InsertData(
                table: "Personeller",
                columns: new[] { "Id", "Ad", "Eposta", "KullaniciAdi", "Rol", "SifreHash", "Soyad", "TcKimlikNo", "Telefon" },
                values: new object[,]
                {
                    { 1, "Sistem", "admin@sigortapro.local", "admin", 1, "240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9", "Yöneticisi", "12345678950", "05550000001" },
                    { 2, "Deniz", "personel@sigortapro.local", "personel", 0, "6A2404186583FBC93043A017AE53F020542036914FC2FD837A3ECA0D1667049D", "Kaya", "23456789138", "05550000002" }
                });

            migrationBuilder.InsertData(
                table: "Araclar",
                columns: new[] { "Id", "AracTipi", "Deger", "Marka", "Model", "MusteriId", "Plaka", "Yil" },
                values: new object[,]
                {
                    { 1, 0, 1200000m, "Toyota", "Corolla", 1, "34ABC123", 2020 },
                    { 2, 2, 900000m, "Ford", "Transit", 2, "06XYZ456", 2015 }
                });

            migrationBuilder.InsertData(
                table: "Policeler",
                columns: new[] { "Id", "BaslangicTarihi", "BinaYasi", "BitisTarihi", "DepremBolgesi", "Durum", "Metrekare", "MusteriId", "PoliceNo", "Prim", "Tur" },
                values: new object[] { 3, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, new DateTime(2027, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, 120, 1, "KNT-2026-0001", 5175m, "Konut" });

            migrationBuilder.InsertData(
                table: "Policeler",
                columns: new[] { "Id", "BaslangicTarihi", "BitisTarihi", "Durum", "KronikHastalikVarMi", "MusteriId", "PoliceNo", "Prim", "SigortaliYasi", "Tur" },
                values: new object[] { 4, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, false, 3, "SGL-2026-0001", 7500m, 45, "Saglik" });

            migrationBuilder.InsertData(
                table: "Policeler",
                columns: new[] { "Id", "AracId", "BaslangicTarihi", "BitisTarihi", "Durum", "HasarsizlikKademesi", "MusteriId", "PoliceNo", "Prim", "Tur" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 2, 1, "KSK-2026-0001", 27600m, "Kasko" },
                    { 2, 2, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2027, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, 2, "TRF-2026-0001", 4050m, "Trafik" }
                });

            migrationBuilder.InsertData(
                table: "HasarDosyalari",
                columns: new[] { "Id", "Aciklama", "Durum", "PoliceId", "RiskSeviyesi", "TahminiTutar", "Tarih", "YapayZekaOzeti" },
                values: new object[] { 1, "Kavşakta kırmızı ışıkta beklerken arkadan gelen araç çarptı. Arka tampon ve bagaj kapağı hasarlı, stop lambası kırıldı. Yaralanan yok, tutanak tutuldu.", 0, 1, null, 18000m, new DateTime(2026, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), null });

            migrationBuilder.InsertData(
                table: "Odemeler",
                columns: new[] { "Id", "OdemeTarihi", "OdendiMi", "PoliceId", "TaksitNo", "Tutar", "VadeTarihi" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 1, 1, 6900m, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, false, 1, 2, 6900m, new DateTime(2027, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, false, 1, 3, 6900m, new DateTime(2027, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, false, 1, 4, 6900m, new DateTime(2027, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 2, 1, 4050m, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_MusteriId",
                table: "Araclar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_Plaka",
                table: "Araclar",
                column: "Plaka",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HasarDosyalari_PoliceId",
                table: "HasarDosyalari",
                column: "PoliceId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_TcKimlikNo",
                table: "Musteriler",
                column: "TcKimlikNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_PoliceId_TaksitNo",
                table: "Odemeler",
                columns: new[] { "PoliceId", "TaksitNo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_KullaniciAdi",
                table: "Personeller",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_TcKimlikNo",
                table: "Personeller",
                column: "TcKimlikNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_AracId",
                table: "Policeler",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_MusteriId",
                table: "Policeler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Policeler_PoliceNo",
                table: "Policeler",
                column: "PoliceNo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HasarDosyalari");

            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Policeler");

            migrationBuilder.DropTable(
                name: "Araclar");

            migrationBuilder.DropTable(
                name: "Musteriler");
        }
    }
}
