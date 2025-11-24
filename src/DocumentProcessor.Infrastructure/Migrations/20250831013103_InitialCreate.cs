using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DocumentProcessor.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dps_dbo");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Department = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ProfilePictureUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    DocumentQuota = table.Column<int>(type: "integer", nullable: true),
                    DocumentsProcessedCount = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "documenttypes",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    isactive = table.Column<bool>(type: "boolean", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    fileextensions = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    keywords = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    processingrules = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTypes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "useractivitylogs",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    userid = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    activity = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    details = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ipaddress = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    useragent = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivityLogs", x => x.id);
                    table.ForeignKey(
                        name: "FK_UserActivityLogs_AspNetUsers_UserId",
                        column: x => x.userid,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documents",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    filename = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    originalfilename = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    fileextension = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    filesize = table.Column<long>(type: "bigint", nullable: false),
                    contenttype = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    storagepath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    s3key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    s3bucket = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    source = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    documenttypeid = table.Column<Guid>(type: "uuid", nullable: true),
                    extractedtext = table.Column<string>(type: "text", nullable: true),
                    summary = table.Column<string>(type: "text", nullable: true),
                    uploadedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    processedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    uploadedby = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    isdeleted = table.Column<bool>(type: "boolean", nullable: false),
                    deletedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    UploadedById = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.id);
                    table.ForeignKey(
                        name: "FK_Documents_AspNetUsers_UploadedById",
                        column: x => x.UploadedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documents_DocumentTypes_DocumentTypeId",
                        column: x => x.documenttypeid,
                        principalSchema: "dps_dbo",
                        principalTable: "documenttypes",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "classifications",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documentid = table.Column<Guid>(type: "uuid", nullable: false),
                    documenttypeid = table.Column<Guid>(type: "uuid", nullable: false),
                    confidencescore = table.Column<double>(type: "double precision", nullable: false),
                    method = table.Column<int>(type: "integer", nullable: false),
                    aimodelused = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    airesponse = table.Column<string>(type: "text", nullable: true),
                    extractedintents = table.Column<string>(type: "text", nullable: true),
                    extractedentities = table.Column<string>(type: "text", nullable: true),
                    ismanuallyverified = table.Column<bool>(type: "boolean", nullable: false),
                    verifiedby = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    verifiedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    classifiedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classifications", x => x.id);
                    table.ForeignKey(
                        name: "FK_Classifications_DocumentTypes_DocumentTypeId",
                        column: x => x.documenttypeid,
                        principalSchema: "dps_dbo",
                        principalTable: "documenttypes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Classifications_Documents_DocumentId",
                        column: x => x.documentid,
                        principalSchema: "dps_dbo",
                        principalTable: "documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "documentmetadata",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documentid = table.Column<Guid>(type: "uuid", nullable: false),
                    author = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    subject = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    keywords = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    creationdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    modificationdate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    pagecount = table.Column<int>(type: "integer", nullable: true),
                    wordcount = table.Column<int>(type: "integer", nullable: true),
                    language = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    custommetadata = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    tags = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentMetadata", x => x.id);
                    table.ForeignKey(
                        name: "FK_DocumentMetadata_Documents_DocumentId",
                        column: x => x.documentid,
                        principalSchema: "dps_dbo",
                        principalTable: "documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "processingqueues",
                schema: "dps_dbo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    documentid = table.Column<Guid>(type: "uuid", nullable: false),
                    processingtype = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    retrycount = table.Column<int>(type: "integer", nullable: false),
                    maxretries = table.Column<int>(type: "integer", nullable: false),
                    startedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    completedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    errormessage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    errordetails = table.Column<string>(type: "text", nullable: true),
                    processorid = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    resultdata = table.Column<string>(type: "text", nullable: true),
                    createdat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    updatedat = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    nextretryat = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcessingQueues", x => x.id);
                    table.ForeignKey(
                        name: "FK_ProcessingQueues_Documents_DocumentId",
                        column: x => x.documentid,
                        principalSchema: "dps_dbo",
                        principalTable: "documents",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "dps_dbo",
                table: "documenttypes",
                columns: new[] { "id", "category", "createdat", "description", "fileextensions", "isactive", "keywords", "name", "priority", "processingrules", "updatedat" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "Financial", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Commercial invoice documents", ".pdf,.doc,.docx", true, null, "Invoice", 1, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "Legal", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Legal contract documents", ".pdf,.doc,.docx", true, null, "Contract", 1, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "Business", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Business reports and analytics", ".pdf,.xlsx,.docx", true, null, "Report", 2, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("44444444-4444-4444-4444-444444444444"), "HR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Resume and CV documents", ".pdf,.doc,.docx", true, null, "Resume", 3, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("55555555-5555-5555-5555-555555555555"), "Communication", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Email correspondence", ".eml,.msg,.txt", true, null, "Email", 3, null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_IsActive",
                table: "AspNetRoles",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CreatedAt",
                table: "AspNetUsers",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_IsActive",
                table: "AspNetUsers",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Classifications_ClassifiedAt",
                schema: "dps_dbo",
                table: "classifications",
                column: "classifiedat");

            migrationBuilder.CreateIndex(
                name: "IX_Classifications_ConfidenceScore",
                schema: "dps_dbo",
                table: "classifications",
                column: "confidencescore");

            migrationBuilder.CreateIndex(
                name: "IX_Classifications_DocumentId_DocumentTypeId",
                schema: "dps_dbo",
                table: "classifications",
                columns: new[] { "documentid", "documenttypeid" });

            migrationBuilder.CreateIndex(
                name: "IX_Classifications_DocumentTypeId",
                schema: "dps_dbo",
                table: "classifications",
                column: "documenttypeid");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentMetadata_DocumentId",
                schema: "dps_dbo",
                table: "documentmetadata",
                column: "documentid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_DocumentTypeId",
                schema: "dps_dbo",
                table: "documents",
                column: "documenttypeid");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_IsDeleted",
                schema: "dps_dbo",
                table: "documents",
                column: "isdeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_Status",
                schema: "dps_dbo",
                table: "documents",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UploadedAt",
                schema: "dps_dbo",
                table: "documents",
                column: "uploadedat");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_UploadedById",
                schema: "dps_dbo",
                table: "documents",
                column: "UploadedById");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_Category",
                schema: "dps_dbo",
                table: "documenttypes",
                column: "category");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_IsActive",
                schema: "dps_dbo",
                table: "documenttypes",
                column: "isactive");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentTypes_Name",
                schema: "dps_dbo",
                table: "documenttypes",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingQueues_CreatedAt",
                schema: "dps_dbo",
                table: "processingqueues",
                column: "createdat");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingQueues_DocumentId",
                schema: "dps_dbo",
                table: "processingqueues",
                column: "documentid");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingQueues_Priority",
                schema: "dps_dbo",
                table: "processingqueues",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingQueues_Status",
                schema: "dps_dbo",
                table: "processingqueues",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessingQueues_Status_Priority",
                schema: "dps_dbo",
                table: "processingqueues",
                columns: new[] { "status", "priority" });

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_Timestamp",
                schema: "dps_dbo",
                table: "useractivitylogs",
                column: "timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_UserActivityLogs_UserId",
                schema: "dps_dbo",
                table: "useractivitylogs",
                column: "userid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "classifications",
                schema: "dps_dbo");

            migrationBuilder.DropTable(
                name: "documentmetadata",
                schema: "dps_dbo");

            migrationBuilder.DropTable(
                name: "processingqueues",
                schema: "dps_dbo");

            migrationBuilder.DropTable(
                name: "useractivitylogs",
                schema: "dps_dbo");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "documents",
                schema: "dps_dbo");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "documenttypes",
                schema: "dps_dbo");
        }
    }
}
