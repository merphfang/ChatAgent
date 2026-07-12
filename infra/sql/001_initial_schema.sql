CREATE TABLE Tenants (
    TenantId nvarchar(64) NOT NULL PRIMARY KEY,
    DisplayName nvarchar(200) NOT NULL,
    CreatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset()
);

CREATE TABLE Conversations (
    ConversationId nvarchar(64) NOT NULL PRIMARY KEY,
    TenantId nvarchar(64) NOT NULL,
    CustomerId nvarchar(128) NOT NULL,
    CreatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset(),
    UpdatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset(),
    CONSTRAINT FK_Conversations_Tenants FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

CREATE TABLE ConversationMessages (
    MessageId bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ConversationId nvarchar(64) NOT NULL,
    Role nvarchar(32) NOT NULL,
    Content nvarchar(max) NOT NULL,
    CreatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset(),
    CONSTRAINT FK_ConversationMessages_Conversations FOREIGN KEY (ConversationId) REFERENCES Conversations(ConversationId)
);

CREATE TABLE AgentToolInvocations (
    ToolInvocationId bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ConversationId nvarchar(64) NOT NULL,
    ToolName nvarchar(128) NOT NULL,
    ArgumentsJson nvarchar(max) NOT NULL,
    ResultSummary nvarchar(1000) NOT NULL,
    CreatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset(),
    CONSTRAINT FK_AgentToolInvocations_Conversations FOREIGN KEY (ConversationId) REFERENCES Conversations(ConversationId)
);

CREATE TABLE KnowledgeCitations (
    CitationId bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ConversationId nvarchar(64) NOT NULL,
    SourceId nvarchar(256) NOT NULL,
    Title nvarchar(500) NOT NULL,
    Confidence float NOT NULL,
    CreatedAt datetimeoffset NOT NULL DEFAULT sysdatetimeoffset(),
    CONSTRAINT FK_KnowledgeCitations_Conversations FOREIGN KEY (ConversationId) REFERENCES Conversations(ConversationId)
);
