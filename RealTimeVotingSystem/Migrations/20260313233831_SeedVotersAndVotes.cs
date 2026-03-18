using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RealTimeVotingSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedVotersAndVotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "StudentId",
                table: "Voters",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Voters",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Voters",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Voters",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 1,
                column: "VoteCount",
                value: 12);

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 2,
                column: "VoteCount",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 3,
                column: "VoteCount",
                value: 5);

            // Use INSERT IGNORE so existing rows (e.g. from prior runs or registration) do not cause duplicate key errors
            migrationBuilder.Sql(@"
                INSERT IGNORE INTO `Voters` (`Id`, `Email`, `FullName`, `PasswordHash`, `RegisteredAt`, `StudentId`)
                VALUES
                (1, 'abebe.k@university.edu', 'Abebe Kebede', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-10 08:00:00', 'STU1001'),
                (2, 'sara.m@university.edu', 'Sara Mohammed', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-10 09:00:00', 'STU1002'),
                (3, 'dawit.t@university.edu', 'Dawit Tesfaye', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-10 10:00:00', 'STU1003'),
                (4, 'meron.a@university.edu', 'Meron Abebe', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-10 11:00:00', 'STU1004'),
                (5, 'yonas.g@university.edu', 'Yonas Getachew', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-11 08:00:00', 'STU1005'),
                (6, 'hanna.t@university.edu', 'Hanna Tadesse', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-11 10:00:00', 'STU1006'),
                (7, 'ephrem.h@university.edu', 'Ephrem Hailu', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-11 12:00:00', 'STU1007'),
                (8, 'tigist.b@university.edu', 'Tigist Bekele', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-11 13:00:00', 'STU1008'),
                (9, 'solomon.d@university.edu', 'Solomon Desta', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-12 08:00:00', 'STU1009'),
                (10, 'rahel.a@university.edu', 'Rahel Assefa', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-12 09:00:00', 'STU1010'),
                (11, 'biruk.a@university.edu', 'Biruk Alemu', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-12 11:00:00', 'STU1011'),
                (12, 'marta.w@university.edu', 'Marta Worku', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-12 12:00:00', 'STU1012'),
                (13, 'kaleb.n@university.edu', 'Kaleb Negash', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-13 08:00:00', 'STU1013'),
                (14, 'selam.g@university.edu', 'Selamawit Girma', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-13 10:00:00', 'STU1014'),
                (15, 'daniel.y@university.edu', 'Daniel Yohannes', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-13 13:00:00', 'STU1015'),
                (16, 'frehiwot.m@university.edu', 'Frehiwot Mulugeta', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-14 08:00:00', 'STU1016'),
                (17, 'samuel.t@university.edu', 'Samuel Tsegaye', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-14 09:00:00', 'STU1017'),
                (18, 'bethlehem.f@university.edu', 'Bethlehem Fikadu', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-14 11:00:00', 'STU1018'),
                (19, 'nathaniel.a@university.edu', 'Nathaniel Addis', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-14 14:00:00', 'STU1019'),
                (20, 'lydia.h@university.edu', 'Lydia Hassen', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-15 08:00:00', 'STU1020'),
                (21, 'michael.t@university.edu', 'Michael Teshome', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-15 10:00:00', 'STU1021'),
                (22, 'ruth.d@university.edu', 'Ruth Demissie', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-15 12:00:00', 'STU1022'),
                (23, 'joseph.k@university.edu', 'Joseph Kebede', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-15 13:00:00', 'STU1023'),
                (24, 'grace.a@university.edu', 'Grace Alemu', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-16 08:00:00', 'STU1024'),
                (25, 'david.h@university.edu', 'David Haile', 'p++a1YGlNxpTbSWwoZUkvLE8dq+WrgS+ECrBGtaRlzY=', '2026-03-16 09:00:00', 'STU1025');
            ");

            migrationBuilder.Sql(@"
                INSERT IGNORE INTO `Votes` (`Id`, `CandidateId`, `Timestamp`, `VoterId`)
                VALUES
                (1, 1, '2026-03-13 09:00:00', 1),
                (2, 1, '2026-03-13 09:02:00', 2),
                (3, 2, '2026-03-13 09:05:00', 3),
                (4, 1, '2026-03-13 09:08:00', 4),
                (5, 3, '2026-03-13 09:12:00', 5),
                (6, 1, '2026-03-13 09:15:00', 6),
                (7, 2, '2026-03-13 09:18:00', 7),
                (8, 1, '2026-03-13 09:22:00', 8),
                (9, 3, '2026-03-13 09:25:00', 9),
                (10, 1, '2026-03-13 09:28:00', 10),
                (11, 2, '2026-03-13 09:32:00', 11),
                (12, 1, '2026-03-13 09:35:00', 12),
                (13, 3, '2026-03-13 09:40:00', 13),
                (14, 2, '2026-03-13 09:45:00', 14),
                (15, 1, '2026-03-13 09:50:00', 15),
                (16, 2, '2026-03-13 09:55:00', 16),
                (17, 1, '2026-03-13 09:58:00', 17),
                (18, 3, '2026-03-13 10:00:00', 18),
                (19, 2, '2026-03-13 10:05:00', 19),
                (20, 1, '2026-03-13 10:10:00', 20),
                (21, 2, '2026-03-13 10:15:00', 21),
                (22, 3, '2026-03-13 10:18:00', 22),
                (23, 1, '2026-03-13 10:22:00', 23),
                (24, 2, '2026-03-13 10:25:00', 24),
                (25, 1, '2026-03-13 10:30:00', 25);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Votes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Voters",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.AlterColumn<string>(
                name: "StudentId",
                table: "Voters",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Voters",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Voters",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Voters",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 1,
                column: "VoteCount",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 2,
                column: "VoteCount",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 3,
                column: "VoteCount",
                value: 0);
        }
    }
}
