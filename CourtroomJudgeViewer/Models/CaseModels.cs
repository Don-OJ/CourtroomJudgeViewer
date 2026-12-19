namespace CourtroomJudgeViewer.Models
{
    public enum CaseStatus { Hearing, Mention, Pretrial, Ruling, Judgement }

    public class CourtCase
    {
        public Guid Id { get; set; }
        public string CaseName { get; set; } = string.Empty;
        public string CaseNumber { get; set; } = string.Empty;
        public CaseStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<AudioSession> Sessions { get; set; } = new();
        public List<CaseAttachment> Attachments { get; set; } = new();
    }

    public class AudioSession
    {
        public Guid Id { get; set; }
        public int SessionNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;       // Server path
        public string? LocalCachedPath { get; set; }                // Judge's local synced copy
        public DateTime RecordedAt { get; set; }
        public TimeSpan Duration { get; set; }
        public string? Transcript { get; set; }
        public List<SessionAnnotation> Annotations { get; set; } = new();
        public bool IsTranscribed => !string.IsNullOrWhiteSpace(Transcript);
    }

    public class SessionAnnotation
    {
        public Guid Id { get; set; }
        public TimeSpan Timestamp { get; set; }
        public string Label { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CaseAttachment
    {
        public Guid Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string StoredFilePath { get; set; } = string.Empty; // Server path
        public string? LocalCachedPath { get; set; }               // Judge's local synced copy
        public string FileType { get; set; } = string.Empty;       // PDF, Word, Image
        public string Category { get; set; } = "Exhibit";          // Exhibit, Ruling, Judgement
        public DateTime AttachedAt { get; set; }
        public bool IsPendingUpload { get; set; }
    }

    public class ProceedingTimelineItem
    {
        public DateTime Timestamp { get; init; }
        public string Kind { get; init; } = string.Empty;          // "Session", "Exhibit", "Ruling", "Judgement"
        public string Title { get; init; } = string.Empty;
        public string Details { get; init; } = string.Empty;
        public AudioSession? Session { get; init; }
        public CaseAttachment? Attachment { get; init; }
    }
}