using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nad.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProtokollUnveraenderbar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // NFR-003, UC-003 BR-002: Kein Protokolleintrag kann geändert oder gelöscht werden.
            migrationBuilder.Sql("""
                CREATE FUNCTION protokolleintrag_unveraenderbar() RETURNS trigger LANGUAGE plpgsql AS $$
                BEGIN
                    RAISE EXCEPTION 'Protokolleinträge können nicht geändert oder gelöscht werden (NFR-003)';
                END;
                $$;
                CREATE TRIGGER protokolleintrag_unveraenderbar
                    BEFORE UPDATE OR DELETE ON protokolleintrag
                    FOR EACH ROW EXECUTE FUNCTION protokolleintrag_unveraenderbar();
                CREATE TRIGGER protokolleintrag_nicht_leeren
                    BEFORE TRUNCATE ON protokolleintrag
                    FOR EACH STATEMENT EXECUTE FUNCTION protokolleintrag_unveraenderbar();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DROP TRIGGER IF EXISTS protokolleintrag_nicht_leeren ON protokolleintrag;
                DROP TRIGGER IF EXISTS protokolleintrag_unveraenderbar ON protokolleintrag;
                DROP FUNCTION IF EXISTS protokolleintrag_unveraenderbar();
                """);
        }
    }
}
