using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SistemaGestionTramites.Infrastructure.Data;

public partial class SistemaGestionTramitesDbContext : DbContext
{
    public SistemaGestionTramitesDbContext(DbContextOptions<SistemaGestionTramitesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActionType> ActionTypes { get; set; }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<DocumentType> DocumentTypes { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Permission> Permissions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<TicketSequence> TicketSequences { get; set; }

    public virtual DbSet<Tramite> Tramites { get; set; }

    public virtual DbSet<TramiteAction> TramiteActions { get; set; }

    public virtual DbSet<TramiteAssignment> TramiteAssignments { get; set; }

    public virtual DbSet<TramiteCategory> TramiteCategories { get; set; }

    public virtual DbSet<TramiteComment> TramiteComments { get; set; }

    public virtual DbSet<TramiteDocument> TramiteDocuments { get; set; }

    public virtual DbSet<TramiteFieldValue> TramiteFieldValues { get; set; }

    public virtual DbSet<TramiteStatus> TramiteStatuses { get; set; }

    public virtual DbSet<TramiteStepInstance> TramiteStepInstances { get; set; }

    public virtual DbSet<TramiteType> TramiteTypes { get; set; }

    public virtual DbSet<TramiteTypeField> TramiteTypeFields { get; set; }

    public virtual DbSet<TramiteTypeRequiredDocument> TramiteTypeRequiredDocuments { get; set; }

    public virtual DbSet<UserArea> UserAreas { get; set; }

    public virtual DbSet<WorkflowDefinition> WorkflowDefinitions { get; set; }

    public virtual DbSet<WorkflowStepDefinition> WorkflowStepDefinitions { get; set; }

    public virtual DbSet<WorkflowTransition> WorkflowTransitions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ActionType>(entity =>
        {
            entity.ToTable("ActionType");

            entity.HasIndex(e => e.Code, "UQ_ActionType_Code").IsUnique();

            entity.Property(e => e.ActionTypeId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(120);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.ToTable("AppUser");

            entity.HasIndex(e => e.Username, "UQ_AppUser_Username").IsUnique();

            entity.Property(e => e.UserId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DocumentNumber).HasMaxLength(30);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FullName).HasMaxLength(250);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAt).HasPrecision(3);
            entity.Property(e => e.Username).HasMaxLength(100);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "UserRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_Role"),
                    l => l.HasOne<AppUser>().WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_UserRole_User"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("UserRole");
                    });
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.ToTable("Area");

            entity.HasIndex(e => e.Code, "UQ_Area_Code").IsUnique();

            entity.Property(e => e.AreaId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.UpdatedAt).HasPrecision(3);

            entity.HasOne(d => d.ParentArea).WithMany(p => p.InverseParentArea)
                .HasForeignKey(d => d.ParentAreaId)
                .HasConstraintName("FK_Area_Parent");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("AuditLog");

            entity.HasIndex(e => e.OccurredAt, "IX_AuditLog_OccurredAt").IsDescending();

            entity.Property(e => e.AuditLogId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Action).HasMaxLength(50);
            entity.Property(e => e.EntityId).HasMaxLength(80);
            entity.Property(e => e.EntityName).HasMaxLength(150);
            entity.Property(e => e.IpAddress).HasMaxLength(50);
            entity.Property(e => e.OccurredAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UserAgent).HasMaxLength(300);

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AuditLog_User");
        });

        modelBuilder.Entity<DocumentType>(entity =>
        {
            entity.ToTable("DocumentType");

            entity.HasIndex(e => e.Code, "UQ_DocumentType_Code").IsUnique();

            entity.Property(e => e.DocumentTypeId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notification");

            entity.HasIndex(e => new { e.UserId, e.IsRead, e.CreatedAt }, "IX_Notification_User_IsRead").IsDescending(false, false, true);

            entity.Property(e => e.NotificationId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Body).HasMaxLength(800);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ReadAt).HasPrecision(3);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Tramite).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.TramiteId)
                .HasConstraintName("FK_Notification_Tramite");

            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Notification_User");
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("Permission");

            entity.HasIndex(e => e.Code, "UQ_Permission_Code").IsUnique();

            entity.Property(e => e.PermissionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(120);
            entity.Property(e => e.Description).HasMaxLength(300);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");

            entity.HasIndex(e => e.Name, "UQ_Role_Name").IsUnique();

            entity.Property(e => e.RoleId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Description).HasMaxLength(300);
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasMany(d => d.Permissions).WithMany(p => p.Roles)
                .UsingEntity<Dictionary<string, object>>(
                    "RolePermission",
                    r => r.HasOne<Permission>().WithMany()
                        .HasForeignKey("PermissionId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolePermission_Permission"),
                    l => l.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RolePermission_Role"),
                    j =>
                    {
                        j.HasKey("RoleId", "PermissionId");
                        j.ToTable("RolePermission");
                    });
        });

        modelBuilder.Entity<TicketSequence>(entity =>
        {
            entity.HasKey(e => e.SequenceYear);

            entity.ToTable("TicketSequence");

            entity.Property(e => e.SequenceYear).ValueGeneratedNever();
        });

        modelBuilder.Entity<Tramite>(entity =>
        {
            entity.ToTable("Tramite");

            entity.HasIndex(e => new { e.ApplicantUserId, e.CreatedAt }, "IX_Tramite_Applicant").IsDescending(false, true);

            entity.HasIndex(e => new { e.CurrentAreaId, e.StatusId, e.CreatedAt }, "IX_Tramite_CurrentArea").IsDescending(false, false, true);

            entity.HasIndex(e => new { e.StatusId, e.CreatedAt }, "IX_Tramite_Status").IsDescending(false, true);

            entity.HasIndex(e => e.TicketCode, "UQ_Tramite_TicketCode").IsUnique();

            entity.Property(e => e.TramiteId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ClosedAt).HasPrecision(3);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Priority).HasDefaultValue((byte)2);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
            entity.Property(e => e.StatusId).HasDefaultValue((byte)1);
            entity.Property(e => e.TicketCode).HasMaxLength(30);
            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.UpdatedAt).HasPrecision(3);

            entity.HasOne(d => d.ApplicantUser).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.ApplicantUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tramite_Applicant");

            entity.HasOne(d => d.CurrentArea).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.CurrentAreaId)
                .HasConstraintName("FK_Tramite_CurrentArea");

            entity.HasOne(d => d.CurrentStepDefinition).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.CurrentStepDefinitionId)
                .HasConstraintName("FK_Tramite_CurrentStep");

            entity.HasOne(d => d.Status).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tramite_Status");

            entity.HasOne(d => d.TramiteType).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.TramiteTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tramite_TramiteType");

            entity.HasOne(d => d.WorkflowDefinition).WithMany(p => p.Tramites)
                .HasForeignKey(d => d.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tramite_WorkflowDefinition");
        });

        modelBuilder.Entity<TramiteAction>(entity =>
        {
            entity.HasKey(e => e.ActionId);

            entity.ToTable("TramiteAction");

            entity.HasIndex(e => new { e.TramiteId, e.PerformedAt }, "IX_TramiteAction_TramiteId");

            entity.Property(e => e.ActionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.PerformedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PublicNotes).HasMaxLength(800);

            entity.HasOne(d => d.ActionType).WithMany(p => p.TramiteActions)
                .HasForeignKey(d => d.ActionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAction_ActionType");

            entity.HasOne(d => d.FromStepInstance).WithMany(p => p.TramiteActionFromStepInstances)
                .HasForeignKey(d => d.FromStepInstanceId)
                .HasConstraintName("FK_TramiteAction_FromStepInstance");

            entity.HasOne(d => d.PerformedByUser).WithMany(p => p.TramiteActions)
                .HasForeignKey(d => d.PerformedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAction_PerformedBy");

            entity.HasOne(d => d.ToStepInstance).WithMany(p => p.TramiteActionToStepInstances)
                .HasForeignKey(d => d.ToStepInstanceId)
                .HasConstraintName("FK_TramiteAction_ToStepInstance");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteActions)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAction_Tramite");
        });

        modelBuilder.Entity<TramiteAssignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId);

            entity.ToTable("TramiteAssignment");

            entity.HasIndex(e => new { e.AreaId, e.Status, e.CreatedAt }, "IX_TramiteAssignment_Area_Status").IsDescending(false, false, true);

            entity.HasIndex(e => new { e.AssignedToUserId, e.Status, e.CreatedAt }, "IX_TramiteAssignment_AssignedTo_Status").IsDescending(false, false, true);

            entity.Property(e => e.AssignmentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CompletedAt).HasPrecision(3);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.StartedAt).HasPrecision(3);
            entity.Property(e => e.Status).HasDefaultValue((byte)1);

            entity.HasOne(d => d.Area).WithMany(p => p.TramiteAssignments)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAssignment_Area");

            entity.HasOne(d => d.AssignedToUser).WithMany(p => p.TramiteAssignments)
                .HasForeignKey(d => d.AssignedToUserId)
                .HasConstraintName("FK_TramiteAssignment_AssignedTo");

            entity.HasOne(d => d.StepInstance).WithMany(p => p.TramiteAssignments)
                .HasForeignKey(d => d.StepInstanceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAssignment_StepInstance");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteAssignments)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteAssignment_Tramite");
        });

        modelBuilder.Entity<TramiteCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);

            entity.ToTable("TramiteCategory");

            entity.HasIndex(e => e.Code, "UQ_TramiteCategory_Code").IsUnique();

            entity.Property(e => e.CategoryId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<TramiteComment>(entity =>
        {
            entity.HasKey(e => e.CommentId);

            entity.ToTable("TramiteComment");

            entity.HasIndex(e => new { e.TramiteId, e.CreatedAt }, "IX_TramiteComment_TramiteId");

            entity.Property(e => e.CommentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.TramiteComments)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteComment_Author");

            entity.HasOne(d => d.StepInstance).WithMany(p => p.TramiteComments)
                .HasForeignKey(d => d.StepInstanceId)
                .HasConstraintName("FK_TramiteComment_StepInstance");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteComments)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteComment_Tramite");
        });

        modelBuilder.Entity<TramiteDocument>(entity =>
        {
            entity.HasKey(e => e.DocumentId);

            entity.ToTable("TramiteDocument");

            entity.HasIndex(e => new { e.TramiteId, e.UploadedAt }, "IX_TramiteDocument_TramiteId").IsDescending(false, true);

            entity.HasIndex(e => e.DocumentTypeId, "IX_TramiteDocument_Type");

            entity.Property(e => e.DocumentId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.ContentType).HasMaxLength(100);
            entity.Property(e => e.FileName).HasMaxLength(260);
            entity.Property(e => e.IsCurrent).HasDefaultValue(true);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Sha256).HasMaxLength(64);
            entity.Property(e => e.StoragePath).HasMaxLength(800);
            entity.Property(e => e.StorageProvider).HasMaxLength(40);
            entity.Property(e => e.UploadedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.VersionNo).HasDefaultValue(1);

            entity.HasOne(d => d.DocumentType).WithMany(p => p.TramiteDocuments)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteDocument_DocumentType");

            entity.HasOne(d => d.StepInstance).WithMany(p => p.TramiteDocuments)
                .HasForeignKey(d => d.StepInstanceId)
                .HasConstraintName("FK_TramiteDocument_StepInstance");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteDocuments)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteDocument_Tramite");

            entity.HasOne(d => d.UploadedByUser).WithMany(p => p.TramiteDocuments)
                .HasForeignKey(d => d.UploadedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteDocument_UploadedBy");
        });

        modelBuilder.Entity<TramiteFieldValue>(entity =>
        {
            entity.ToTable("TramiteFieldValue");

            entity.HasIndex(e => e.TramiteId, "IX_TramiteFieldValue_TramiteId");

            entity.HasIndex(e => new { e.TramiteId, e.FieldKey }, "UQ_TramiteFieldValue").IsUnique();

            entity.Property(e => e.TramiteFieldValueId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.FieldKey).HasMaxLength(80);
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ValueDate).HasPrecision(3);
            entity.Property(e => e.ValueNumber).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteFieldValues)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteFieldValue_Tramite");
        });

        modelBuilder.Entity<TramiteStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId);

            entity.ToTable("TramiteStatus");

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TramiteStepInstance>(entity =>
        {
            entity.HasKey(e => e.StepInstanceId);

            entity.ToTable("TramiteStepInstance");

            entity.HasIndex(e => new { e.TramiteId, e.StartedAt }, "IX_TramiteStepInstance_TramiteId");

            entity.Property(e => e.StepInstanceId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.EndedAt).HasPrecision(3);
            entity.Property(e => e.StartedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Area).WithMany(p => p.TramiteStepInstances)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteStepInstance_Area");

            entity.HasOne(d => d.ClosedByUser).WithMany(p => p.TramiteStepInstances)
                .HasForeignKey(d => d.ClosedByUserId)
                .HasConstraintName("FK_TramiteStepInstance_ClosedBy");

            entity.HasOne(d => d.OutcomeActionType).WithMany(p => p.TramiteStepInstances)
                .HasForeignKey(d => d.OutcomeActionTypeId)
                .HasConstraintName("FK_TramiteStepInstance_OutcomeAction");

            entity.HasOne(d => d.StepDefinition).WithMany(p => p.TramiteStepInstances)
                .HasForeignKey(d => d.StepDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteStepInstance_StepDefinition");

            entity.HasOne(d => d.Tramite).WithMany(p => p.TramiteStepInstances)
                .HasForeignKey(d => d.TramiteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteStepInstance_Tramite");
        });

        modelBuilder.Entity<TramiteType>(entity =>
        {
            entity.ToTable("TramiteType");

            entity.HasIndex(e => e.Code, "UQ_TramiteType_Code").IsUnique();

            entity.Property(e => e.TramiteTypeId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.Code).HasMaxLength(80);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DefaultPriority).HasDefaultValue((byte)2);
            entity.Property(e => e.Description).HasMaxLength(800);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasPrecision(3);

            entity.HasOne(d => d.Category).WithMany(p => p.TramiteTypes)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteType_Category");
        });

        modelBuilder.Entity<TramiteTypeField>(entity =>
        {
            entity.ToTable("TramiteTypeField");

            entity.HasIndex(e => e.TramiteTypeId, "IX_TramiteTypeField_TramiteTypeId");

            entity.HasIndex(e => new { e.TramiteTypeId, e.FieldKey }, "UQ_TramiteTypeField").IsUnique();

            entity.Property(e => e.TramiteTypeFieldId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.DataType).HasMaxLength(30);
            entity.Property(e => e.FieldKey).HasMaxLength(80);
            entity.Property(e => e.Label).HasMaxLength(150);

            entity.HasOne(d => d.TramiteType).WithMany(p => p.TramiteTypeFields)
                .HasForeignKey(d => d.TramiteTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TramiteTypeField_TramiteType");
        });

        modelBuilder.Entity<TramiteTypeRequiredDocument>(entity =>
        {
            entity.HasKey(e => e.RequiredDocId);

            entity.ToTable("TramiteTypeRequiredDocument");

            entity.HasIndex(e => new { e.TramiteTypeId, e.DocumentTypeId }, "UQ_TTRD").IsUnique();

            entity.Property(e => e.RequiredDocId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.IsRequired).HasDefaultValue(true);
            entity.Property(e => e.MinCount).HasDefaultValue(1);

            entity.HasOne(d => d.DocumentType).WithMany(p => p.TramiteTypeRequiredDocuments)
                .HasForeignKey(d => d.DocumentTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTRD_DocumentType");

            entity.HasOne(d => d.TramiteType).WithMany(p => p.TramiteTypeRequiredDocuments)
                .HasForeignKey(d => d.TramiteTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TTRD_TramiteType");
        });

        modelBuilder.Entity<UserArea>(entity =>
        {
            entity.ToTable("UserArea");

            entity.HasIndex(e => e.AreaId, "IX_UserArea_AreaId");

            entity.HasIndex(e => e.UserId, "IX_UserArea_UserId");

            entity.Property(e => e.UserAreaId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Area).WithMany(p => p.UserAreas)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserArea_Area");

            entity.HasOne(d => d.User).WithMany(p => p.UserAreas)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserArea_User");
        });

        modelBuilder.Entity<WorkflowDefinition>(entity =>
        {
            entity.ToTable("WorkflowDefinition");

            entity.HasIndex(e => e.TramiteTypeId, "IX_WorkflowDefinition_TramiteTypeId");

            entity.HasIndex(e => new { e.TramiteTypeId, e.Version }, "UQ_WorkflowDefinition").IsUnique();

            entity.Property(e => e.WorkflowDefinitionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.WorkflowDefinitions)
                .HasForeignKey(d => d.CreatedByUserId)
                .HasConstraintName("FK_WorkflowDefinition_CreatedBy");

            entity.HasOne(d => d.TramiteType).WithMany(p => p.WorkflowDefinitions)
                .HasForeignKey(d => d.TramiteTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowDefinition_TramiteType");
        });

        modelBuilder.Entity<WorkflowStepDefinition>(entity =>
        {
            entity.HasKey(e => e.StepDefinitionId);

            entity.ToTable("WorkflowStepDefinition");

            entity.HasIndex(e => e.AreaId, "IX_WorkflowStepDefinition_AreaId");

            entity.HasIndex(e => e.WorkflowDefinitionId, "IX_WorkflowStepDefinition_WorkflowDefinitionId");

            entity.HasIndex(e => new { e.WorkflowDefinitionId, e.StepCode }, "UQ_WorkflowStepDefinition").IsUnique();

            entity.Property(e => e.StepDefinitionId).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.StepCode).HasMaxLength(80);
            entity.Property(e => e.StepName).HasMaxLength(200);

            entity.HasOne(d => d.Area).WithMany(p => p.WorkflowStepDefinitions)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowStepDefinition_Area");

            entity.HasOne(d => d.WorkflowDefinition).WithMany(p => p.WorkflowStepDefinitions)
                .HasForeignKey(d => d.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowStepDefinition_WorkflowDefinition");
        });

        modelBuilder.Entity<WorkflowTransition>(entity =>
        {
            entity.HasKey(e => e.TransitionId);

            entity.ToTable("WorkflowTransition");

            entity.HasIndex(e => e.FromStepDefinitionId, "IX_WorkflowTransition_FromStep");

            entity.HasIndex(e => e.WorkflowDefinitionId, "IX_WorkflowTransition_WorkflowDefinition");

            entity.Property(e => e.TransitionId).HasDefaultValueSql("(newsequentialid())");

            entity.HasOne(d => d.ActionType).WithMany(p => p.WorkflowTransitions)
                .HasForeignKey(d => d.ActionTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowTransition_ActionType");

            entity.HasOne(d => d.FromStepDefinition).WithMany(p => p.WorkflowTransitionFromStepDefinitions)
                .HasForeignKey(d => d.FromStepDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowTransition_FromStep");

            entity.HasOne(d => d.ToStepDefinition).WithMany(p => p.WorkflowTransitionToStepDefinitions)
                .HasForeignKey(d => d.ToStepDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowTransition_ToStep");

            entity.HasOne(d => d.WorkflowDefinition).WithMany(p => p.WorkflowTransitions)
                .HasForeignKey(d => d.WorkflowDefinitionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkflowTransition_WorkflowDefinition");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
