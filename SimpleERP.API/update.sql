BEGIN TRANSACTION;
CREATE TABLE [ChatMessages] (
    [Id] int NOT NULL IDENTITY,
    [SenderId] int NOT NULL,
    [ReceiverId] int NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [SentAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ChatMessages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ChatMessages_Employees_ReceiverId] FOREIGN KEY ([ReceiverId]) REFERENCES [Employees] ([EmployeeId]),
    CONSTRAINT [FK_ChatMessages_Employees_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [Employees] ([EmployeeId])
);

CREATE INDEX [IX_ChatMessages_ReceiverId] ON [ChatMessages] ([ReceiverId]);

CREATE INDEX [IX_ChatMessages_SenderId] ON [ChatMessages] ([SenderId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260828033916_AddChatMessages', N'10.0.9');

COMMIT;
GO

