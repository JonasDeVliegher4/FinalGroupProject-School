using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rise.Persistence.Migrations
{
   public partial class initialMigration : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("SqlServer:CharSet", "utf8mb4");

        // Cinemas Table
        migrationBuilder.CreateTable(
            name: "Cinemas",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(maxLength: 2000, nullable: false),
                Phone = table.Column<string>(maxLength: 2000, nullable: false),
                Street = table.Column<string>(maxLength: 2000, nullable: false),
                Nr = table.Column<string>(maxLength: 2000, nullable: false),
                City = table.Column<string>(maxLength: 2000, nullable: false),
                PostalCode = table.Column<string>(maxLength: 2000, nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cinemas", x => x.Id);
            });

        // Genre Table
        migrationBuilder.CreateTable(
            name: "Genre",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                Description = table.Column<string>(maxLength: 250, nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Genre", x => x.Id);
            });

        // Shows Table
        migrationBuilder.CreateTable(
            name: "Shows",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                Directors = table.Column<string>(maxLength: 2000, nullable: true),
                GenreId = table.Column<int>(nullable: false),
                Language = table.Column<string>(maxLength: 2000, nullable: true),
                ReleaseDate = table.Column<DateTime>(nullable: false),
                Duration = table.Column<int>(nullable: false),
                Subtitles = table.Column<string>(maxLength: 2000, nullable: true),
                Guide = table.Column<string>(maxLength: 2000, nullable: true),
                Synopsis = table.Column<string>(maxLength: 2000, nullable: true),
                Title = table.Column<string>(maxLength: 2000, nullable: true),
                Poster = table.Column<string>(maxLength: 2000, nullable: true),
                PosterAndroid = table.Column<string>(maxLength: 2000, nullable: true),
                ShowShot = table.Column<string>(maxLength: 2000, nullable: true),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Shows", x => x.Id);
                 table.ForeignKey(
                    name: "FK_Shows_Genres_GenreId",
                    column: x => x.GenreId,
                    principalTable: "Shows",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.NoAction);
            });

        // Screens Table
        migrationBuilder.CreateTable(
            name: "Screens",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                CinemaId = table.Column<int>(nullable: false),
                Name = table.Column<string>(maxLength: 2000, nullable: false),
                SeatCapacity = table.Column<int>(nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Screens", x => x.Id);
                table.ForeignKey(
                    name: "FK_Screens_Cinemas_CinemaId",
                    column: x => x.CinemaId,
                    principalTable: "Cinemas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Users Table
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                Email = table.Column<string>(maxLength: 2000, nullable: false),
                //UserName = table.Column<string>(maxLength: 2000, nullable: false),
                FavoriteCinemaId = table.Column<int>(nullable: false),
                AuthId = table.Column<string>(maxLength: 2000, nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
                table.ForeignKey(
                    name: "FK_Users_Cinemas_FavoriteCinemaId",
                    column: x => x.FavoriteCinemaId,
                    principalTable: "Cinemas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.NoAction);
            });

        // Showings Table
        migrationBuilder.CreateTable(
            name: "Showings",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                ScreenId = table.Column<int>(nullable: false),
                ShowId = table.Column<int>(nullable: false),
                ShowTime = table.Column<DateTime>(nullable: false),
                ShowDate = table.Column<DateTime>(nullable: false),
                Price = table.Column<double>(nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Showings", x => x.Id);
                table.ForeignKey(
                    name: "FK_Showings_Screens_ScreenId",
                    column: x => x.ScreenId,
                    principalTable: "Screens",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Showings_Shows_ShowId",
                    column: x => x.ShowId,
                    principalTable: "Shows",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        // Tickets Table
        migrationBuilder.CreateTable(
            name: "Tickets",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false)
                    .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                ShowingId = table.Column<int>(nullable: false),
                UserId = table.Column<int>(nullable: false),
                CreatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                UpdatedAt = table.Column<DateTime>(nullable: false, defaultValueSql: "GETUTCDATE()"),  // Default to UTC DateTime
                IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)  // Default to false
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Tickets", x => x.Id);
                table.ForeignKey(
                    name: "FK_Tickets_Showings_ShowingId",
                    column: x => x.ShowingId,
                    principalTable: "Showings",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.NoAction);
                table.ForeignKey(
                    name: "FK_Tickets_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Tickets");

        migrationBuilder.DropTable(
            name: "Showings");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "Screens");

        migrationBuilder.DropTable(
            name: "Shows");

        migrationBuilder.DropTable(
            name: "Genre");

        migrationBuilder.DropTable(
            name: "Cinemas");
    }
}

}

