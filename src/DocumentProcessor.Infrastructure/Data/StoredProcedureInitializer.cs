using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DocumentProcessor.Infrastructure.Data;

/// <summary>
/// Initializes database functions at application startup to avoid the need for database migrations.
/// Creates optimized PostgreSQL functions for document and document type retrieval operations.
/// </summary>
public static class StoredProcedureInitializer
{
    /// <summary>
    /// Creates or updates all PostgreSQL functions used by the DocumentRepository and DocumentTypeRepository.
    /// This approach allows for function implementation without requiring database migrations.
    /// </summary>
    /// <param name="context">The database context to execute function creation</param>
    /// <param name="logger">Logger for tracking initialization progress</param>
    public static async Task InitializeStoredProceduresAsync(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Initializing PostgreSQL functions...");

            // Create function: get_document_by_id
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_document_by_id(p_document_id uuid)
                RETURNS TABLE (
                    id uuid,
                    filename varchar,
                    originalfilename varchar,
                    fileextension varchar,
                    filesize bigint,
                    contenttype varchar,
                    storagepath varchar,
                    s3key varchar,
                    s3bucket varchar,
                    source integer,
                    status integer,
                    documenttypeid uuid,
                    extractedtext text,
                    summary text,
                    uploadedat timestamp,
                    processedat timestamp,
                    uploadedby varchar,
                    createdat timestamp,
                    updatedat timestamp,
                    isdeleted numeric,
                    deletedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        filename,
                        originalfilename,
                        fileextension,
                        filesize,
                        contenttype,
                        storagepath,
                        s3key,
                        s3bucket,
                        source,
                        status,
                        documenttypeid,
                        extractedtext,
                        summary,
                        uploadedat,
                        processedat,
                        uploadedby,
                        createdat,
                        updatedat,
                        isdeleted,
                        deletedat
                    FROM dps_dbo.documents
                    WHERE id = p_document_id;
                $$;
            ");

            // Create function: get_all_documents
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_all_documents()
                RETURNS TABLE (
                    id uuid,
                    filename varchar,
                    originalfilename varchar,
                    fileextension varchar,
                    filesize bigint,
                    contenttype varchar,
                    storagepath varchar,
                    s3key varchar,
                    s3bucket varchar,
                    source integer,
                    status integer,
                    documenttypeid uuid,
                    extractedtext text,
                    summary text,
                    uploadedat timestamp,
                    processedat timestamp,
                    uploadedby varchar,
                    createdat timestamp,
                    updatedat timestamp,
                    isdeleted numeric,
                    deletedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        filename,
                        originalfilename,
                        fileextension,
                        filesize,
                        contenttype,
                        storagepath,
                        s3key,
                        s3bucket,
                        source,
                        status,
                        documenttypeid,
                        extractedtext,
                        summary,
                        uploadedat,
                        processedat,
                        uploadedby,
                        createdat,
                        updatedat,
                        isdeleted,
                        deletedat
                    FROM dps_dbo.documents
                    WHERE isdeleted = 0
                    ORDER BY uploadedat DESC;
                $$;
            ");

            // Create function: get_documents_by_user
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_documents_by_user(p_user_id varchar)
                RETURNS TABLE (
                    id uuid,
                    filename varchar,
                    originalfilename varchar,
                    fileextension varchar,
                    filesize bigint,
                    contenttype varchar,
                    storagepath varchar,
                    s3key varchar,
                    s3bucket varchar,
                    source integer,
                    status integer,
                    documenttypeid uuid,
                    extractedtext text,
                    summary text,
                    uploadedat timestamp,
                    processedat timestamp,
                    uploadedby varchar,
                    createdat timestamp,
                    updatedat timestamp,
                    isdeleted numeric,
                    deletedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        filename,
                        originalfilename,
                        fileextension,
                        filesize,
                        contenttype,
                        storagepath,
                        s3key,
                        s3bucket,
                        source,
                        status,
                        documenttypeid,
                        extractedtext,
                        summary,
                        uploadedat,
                        processedat,
                        uploadedby,
                        createdat,
                        updatedat,
                        isdeleted,
                        deletedat
                    FROM dps_dbo.documents
                    WHERE uploadedby = p_user_id AND isdeleted = 0
                    ORDER BY uploadedat DESC;
                $$;
            ");

            // Create function: get_recent_documents
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_recent_documents(p_days integer DEFAULT 7, p_limit integer DEFAULT 100)
                RETURNS TABLE (
                    id uuid,
                    filename varchar,
                    originalfilename varchar,
                    fileextension varchar,
                    filesize bigint,
                    contenttype varchar,
                    storagepath varchar,
                    s3key varchar,
                    s3bucket varchar,
                    source integer,
                    status integer,
                    documenttypeid uuid,
                    extractedtext text,
                    summary text,
                    uploadedat timestamp,
                    processedat timestamp,
                    uploadedby varchar,
                    createdat timestamp,
                    updatedat timestamp,
                    isdeleted numeric,
                    deletedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        filename,
                        originalfilename,
                        fileextension,
                        filesize,
                        contenttype,
                        storagepath,
                        s3key,
                        s3bucket,
                        source,
                        status,
                        documenttypeid,
                        extractedtext,
                        summary,
                        uploadedat,
                        processedat,
                        uploadedby,
                        createdat,
                        updatedat,
                        isdeleted,
                        deletedat
                    FROM dps_dbo.documents
                    WHERE uploadedat >= (CURRENT_TIMESTAMP - (p_days || ' days')::interval) AND isdeleted = 0
                    ORDER BY uploadedat DESC
                    LIMIT p_limit;
                $$;
            ");

            // Create function: get_paged_documents
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_paged_documents(p_page_number integer DEFAULT 1, p_page_size integer DEFAULT 10)
                RETURNS TABLE (
                    id uuid,
                    filename varchar,
                    originalfilename varchar,
                    fileextension varchar,
                    filesize bigint,
                    contenttype varchar,
                    storagepath varchar,
                    s3key varchar,
                    s3bucket varchar,
                    source integer,
                    status integer,
                    documenttypeid uuid,
                    extractedtext text,
                    summary text,
                    uploadedat timestamp,
                    processedat timestamp,
                    uploadedby varchar,
                    createdat timestamp,
                    updatedat timestamp,
                    isdeleted numeric,
                    deletedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        filename,
                        originalfilename,
                        fileextension,
                        filesize,
                        contenttype,
                        storagepath,
                        s3key,
                        s3bucket,
                        source,
                        status,
                        documenttypeid,
                        extractedtext,
                        summary,
                        uploadedat,
                        processedat,
                        uploadedby,
                        createdat,
                        updatedat,
                        isdeleted,
                        deletedat
                    FROM dps_dbo.documents
                    WHERE isdeleted = 0
                    ORDER BY uploadedat DESC
                    OFFSET (p_page_number - 1) * p_page_size
                    LIMIT p_page_size;
                $$;
            ");

            // Create function: get_document_types
            await context.Database.ExecuteSqlRawAsync(@"
                CREATE OR REPLACE FUNCTION dps_dbo.get_document_types()
                RETURNS TABLE (
                    id uuid,
                    name varchar,
                    description varchar,
                    category varchar,
                    isactive numeric,
                    priority integer,
                    fileextensions varchar,
                    keywords varchar,
                    processingrules varchar,
                    createdat timestamp,
                    updatedat timestamp
                )
                LANGUAGE sql
                AS $$
                    SELECT 
                        id,
                        name,
                        description,
                        category,
                        isactive,
                        priority,
                        fileextensions,
                        keywords,
                        processingrules,
                        createdat,
                        updatedat
                    FROM dps_dbo.documenttypes
                    WHERE isactive = 1
                    ORDER BY name;
                $$;
            ");

            logger.LogInformation("PostgreSQL functions initialized successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error initializing stored procedures");
            throw;
        }
    }
}