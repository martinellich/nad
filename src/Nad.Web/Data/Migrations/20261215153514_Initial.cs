using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Nad.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "berechtigte_stelle",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ebene = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_berechtigte_stelle", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "gemeinde",
                columns: table => new
                {
                    bfs_nummer = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    kanton = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_gemeinde", x => x.bfs_nummer);
                });

            migrationBuilder.CreateTable(
                name: "zweck",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    bezeichnung = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    grundlage = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_zweck", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "benutzer",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    benutzername = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    rolle = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    berechtigte_stelle_id = table.Column<long>(type: "bigint", nullable: true),
                    bfs_nummer = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_benutzer", x => x.id);
                    table.CheckConstraint("ck_benutzer_rolle", "(rolle = 'Sachbearbeitende' AND berechtigte_stelle_id IS NOT NULL AND bfs_nummer IS NULL) OR (rolle = 'Einwohnerregister' AND bfs_nummer IS NOT NULL AND berechtigte_stelle_id IS NULL) OR (rolle = 'Datenschutzverantwortliche' AND bfs_nummer IS NULL AND berechtigte_stelle_id IS NULL)");
                    table.ForeignKey(
                        name: "FK_benutzer_berechtigte_stelle_berechtigte_stelle_id",
                        column: x => x.berechtigte_stelle_id,
                        principalTable: "berechtigte_stelle",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_benutzer_gemeinde_bfs_nummer",
                        column: x => x.bfs_nummer,
                        principalTable: "gemeinde",
                        principalColumn: "bfs_nummer");
                });

            migrationBuilder.CreateTable(
                name: "person",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ahv_nummer = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    vorname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    geburtsdatum = table.Column<DateOnly>(type: "date", nullable: false),
                    strasse = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    hausnummer = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    postleitzahl = table.Column<int>(type: "integer", nullable: false),
                    ort = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    wohnsitzgemeinde = table.Column<int>(type: "integer", nullable: false),
                    wohnsitz_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    stichtag = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_person", x => x.id);
                    table.CheckConstraint("ck_person_postleitzahl", "postleitzahl BETWEEN 1000 AND 9999");
                    table.ForeignKey(
                        name: "FK_person_gemeinde_wohnsitzgemeinde",
                        column: x => x.wohnsitzgemeinde,
                        principalTable: "gemeinde",
                        principalColumn: "bfs_nummer",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stelle_zweck",
                columns: table => new
                {
                    berechtigte_stelle_id = table.Column<long>(type: "bigint", nullable: false),
                    zweck_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stelle_zweck", x => new { x.berechtigte_stelle_id, x.zweck_id });
                    table.ForeignKey(
                        name: "FK_stelle_zweck_berechtigte_stelle_berechtigte_stelle_id",
                        column: x => x.berechtigte_stelle_id,
                        principalTable: "berechtigte_stelle",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_stelle_zweck_zweck_zweck_id",
                        column: x => x.zweck_id,
                        principalTable: "zweck",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "adressmutation",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    person_id = table.Column<long>(type: "bigint", nullable: false),
                    gemeinde = table.Column<int>(type: "integer", nullable: false),
                    mutationsart = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    stichtag = table.Column<DateOnly>(type: "date", nullable: false),
                    strasse = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    hausnummer = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    postleitzahl = table.Column<int>(type: "integer", nullable: true),
                    ort = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    empfangen_am = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_adressmutation", x => x.id);
                    table.CheckConstraint("ck_adressmutation_adresse", "(mutationsart IN ('Zuzug','Umzug') AND strasse IS NOT NULL AND postleitzahl IS NOT NULL AND ort IS NOT NULL) OR (mutationsart = 'Wegzug' AND strasse IS NULL AND hausnummer IS NULL AND postleitzahl IS NULL AND ort IS NULL)");
                    table.ForeignKey(
                        name: "FK_adressmutation_gemeinde_gemeinde",
                        column: x => x.gemeinde,
                        principalTable: "gemeinde",
                        principalColumn: "bfs_nummer",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_adressmutation_person_person_id",
                        column: x => x.person_id,
                        principalTable: "person",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "protokolleintrag",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    zeitpunkt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    benutzer_id = table.Column<long>(type: "bigint", nullable: false),
                    berechtigte_stelle_id = table.Column<long>(type: "bigint", nullable: false),
                    zweck_id = table.Column<long>(type: "bigint", nullable: false),
                    identifikationsmerkmale = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    anzahl_treffer = table.Column<int>(type: "integer", nullable: false),
                    person_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_protokolleintrag", x => x.id);
                    table.CheckConstraint("ck_protokolleintrag_person", "(person_id IS NOT NULL) = (anzahl_treffer = 1)");
                    table.CheckConstraint("ck_protokolleintrag_treffer", "anzahl_treffer BETWEEN 0 AND 1000000");
                    table.ForeignKey(
                        name: "FK_protokolleintrag_benutzer_benutzer_id",
                        column: x => x.benutzer_id,
                        principalTable: "benutzer",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_protokolleintrag_berechtigte_stelle_berechtigte_stelle_id",
                        column: x => x.berechtigte_stelle_id,
                        principalTable: "berechtigte_stelle",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_protokolleintrag_person_person_id",
                        column: x => x.person_id,
                        principalTable: "person",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_protokolleintrag_zweck_zweck_id",
                        column: x => x.zweck_id,
                        principalTable: "zweck",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "benutzer",
                columns: new[] { "id", "benutzername", "berechtigte_stelle_id", "bfs_nummer", "name", "rolle" },
                values: new object[] { 5L, "d.weber", null, null, "Daniel Weber", "Datenschutzverantwortliche" });

            migrationBuilder.InsertData(
                table: "berechtigte_stelle",
                columns: new[] { "id", "ebene", "name" },
                values: new object[,]
                {
                    { 1L, "Kanton", "Steueramt Kanton Bern" },
                    { 2L, "Bund", "Zentrale Ausgleichsstelle" },
                    { 3L, "Kanton", "Betreibungsamt Bern-Mittelland" }
                });

            migrationBuilder.InsertData(
                table: "gemeinde",
                columns: new[] { "bfs_nummer", "kanton", "name" },
                values: new object[,]
                {
                    { 261, "ZH", "Zürich" },
                    { 351, "BE", "Bern" },
                    { 355, "BE", "Köniz" },
                    { 371, "BE", "Biel/Bienne" },
                    { 942, "BE", "Thun" },
                    { 2701, "BS", "Basel" },
                    { 5586, "VD", "Lausanne" },
                    { 6621, "GE", "Genève" }
                });

            migrationBuilder.InsertData(
                table: "zweck",
                columns: new[] { "id", "bezeichnung", "grundlage" },
                values: new object[,]
                {
                    { 1L, "Steuerveranlagung", "Steuerharmonisierungsgesetz (StHG)" },
                    { 2L, "Zustellung Versicherungsentscheid", "AHV-Gesetz (AHVG)" },
                    { 3L, "Zustellung Betreibungsurkunde", "Schuldbetreibungs- und Konkursgesetz (SchKG)" },
                    { 4L, "Bezug Quellensteuer", "Steuerharmonisierungsgesetz (StHG)" }
                });

            migrationBuilder.InsertData(
                table: "benutzer",
                columns: new[] { "id", "benutzername", "berechtigte_stelle_id", "bfs_nummer", "name", "rolle" },
                values: new object[,]
                {
                    { 1L, "register-bern", null, 351, "Einwohnerregister Bern", "Einwohnerregister" },
                    { 2L, "register-thun", null, 942, "Einwohnerregister Thun", "Einwohnerregister" },
                    { 3L, "s.keller", 1L, null, "Sandra Keller", "Sachbearbeitende" },
                    { 4L, "m.roth", 2L, null, "Marco Roth", "Sachbearbeitende" }
                });

            migrationBuilder.InsertData(
                table: "stelle_zweck",
                columns: new[] { "berechtigte_stelle_id", "zweck_id" },
                values: new object[,]
                {
                    { 1L, 1L },
                    { 1L, 4L },
                    { 2L, 2L },
                    { 3L, 3L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_adressmutation_gemeinde",
                table: "adressmutation",
                column: "gemeinde");

            migrationBuilder.CreateIndex(
                name: "IX_adressmutation_person_id",
                table: "adressmutation",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "IX_benutzer_benutzername",
                table: "benutzer",
                column: "benutzername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_benutzer_berechtigte_stelle_id",
                table: "benutzer",
                column: "berechtigte_stelle_id");

            migrationBuilder.CreateIndex(
                name: "IX_benutzer_bfs_nummer",
                table: "benutzer",
                column: "bfs_nummer");

            migrationBuilder.CreateIndex(
                name: "IX_berechtigte_stelle_name",
                table: "berechtigte_stelle",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_person_ahv_nummer",
                table: "person",
                column: "ahv_nummer",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_person_wohnsitzgemeinde",
                table: "person",
                column: "wohnsitzgemeinde");

            migrationBuilder.CreateIndex(
                name: "IX_protokolleintrag_benutzer_id",
                table: "protokolleintrag",
                column: "benutzer_id");

            migrationBuilder.CreateIndex(
                name: "IX_protokolleintrag_berechtigte_stelle_id",
                table: "protokolleintrag",
                column: "berechtigte_stelle_id");

            migrationBuilder.CreateIndex(
                name: "IX_protokolleintrag_person_id",
                table: "protokolleintrag",
                column: "person_id");

            migrationBuilder.CreateIndex(
                name: "IX_protokolleintrag_zeitpunkt",
                table: "protokolleintrag",
                column: "zeitpunkt");

            migrationBuilder.CreateIndex(
                name: "IX_protokolleintrag_zweck_id",
                table: "protokolleintrag",
                column: "zweck_id");

            migrationBuilder.CreateIndex(
                name: "IX_stelle_zweck_zweck_id",
                table: "stelle_zweck",
                column: "zweck_id");

            migrationBuilder.CreateIndex(
                name: "IX_zweck_bezeichnung",
                table: "zweck",
                column: "bezeichnung",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "adressmutation");

            migrationBuilder.DropTable(
                name: "protokolleintrag");

            migrationBuilder.DropTable(
                name: "stelle_zweck");

            migrationBuilder.DropTable(
                name: "benutzer");

            migrationBuilder.DropTable(
                name: "person");

            migrationBuilder.DropTable(
                name: "zweck");

            migrationBuilder.DropTable(
                name: "berechtigte_stelle");

            migrationBuilder.DropTable(
                name: "gemeinde");
        }
    }
}
