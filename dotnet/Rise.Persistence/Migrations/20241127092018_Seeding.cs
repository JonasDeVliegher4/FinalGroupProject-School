using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Rise.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
     

           


            migrationBuilder.AddColumn<string>(
                name: "TrailerLink",
                table: "Shows",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

           

        
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.DropColumn(
                name: "TrailerLink",
                table: "Shows");

           

            

            

    
    }
}
}
