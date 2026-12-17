using Microsoft.EntityFrameworkCore.Migrations;
using Pgvector;

#nullable disable

namespace StarlingHome.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomTypeEmbedding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Vector>(
                name: "Embedding",
                table: "RoomTypes",
                type: "vector(768)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoomTypes_Embedding",
                table: "RoomTypes",
                column: "Embedding")
                .Annotation("Npgsql:IndexMethod", "hnsw")
                .Annotation("Npgsql:IndexOperators", new[] { "vector_cosine_ops" })
                .Annotation("Npgsql:StorageParameter:ef_construction", 64)
                .Annotation("Npgsql:StorageParameter:m", 16);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RoomTypes_Embedding",
                table: "RoomTypes");

            migrationBuilder.DropColumn(
                name: "Embedding",
                table: "RoomTypes");
        }
    }
}
