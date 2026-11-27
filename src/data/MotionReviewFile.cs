using System.Collections.ObjectModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using FlashManFight.Core.Samples;

namespace FlashManFight.Data;

public enum MotionVerdict
{
    Pending, NeedsChanges, Accepted
}

/// <summary>One author's notes for one versioned action. An unopened or unedited action creates no file.</summary>
public sealed class MotionReviewFile
{
    private sealed record Document(int SchemaVersion, string SourceRevision,
        [property: JsonPropertyName("actionId")] string ActionID, [property: JsonPropertyName("actorId")] string ActorID,
        int FirstFrame, int LastFrame, MotionVerdict Verdict, SortedDictionary<int, string> FrameNotes);

    private static readonly JsonSerializerOptions s_json = new()
    {
        WriteIndented = true,
        RespectRequiredConstructorParameters = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        Converters = { new JsonStringEnumConverter<MotionVerdict>(allowIntegerValues: false) }
    };
    private Document m_document;
    private string? m_original;
    public string FilePath
    {
        get;
    }
    public MotionVerdict Verdict => m_document.Verdict;
    public IReadOnlyDictionary<int, string> FrameNotes => new ReadOnlyDictionary<int, string>(m_document.FrameNotes);

    public MotionReviewFile(string directory, MotionReviewClip clip)
    {
        FilePath = Path.Combine(directory, NeonDuelTake.REVISION, clip.ID + ".json");
        m_document = new(1, NeonDuelTake.REVISION, clip.ID, clip.Track.ID.Value, clip.FirstFrame,
            clip.LastFrame, MotionVerdict.Pending, []);
        m_original = readExisting();
        if (m_original is null)
        {
            return;
        }
        var doc = JsonSerializer.Deserialize<Document>(m_original, s_json);
        if (doc is null || doc.SchemaVersion != 1 || doc.ActionID != clip.ID || doc.SourceRevision != NeonDuelTake.REVISION ||
            doc.ActorID != clip.Track.ID.Value || doc.FirstFrame != clip.FirstFrame || doc.LastFrame != clip.LastFrame ||
            doc.FrameNotes is null || doc.FrameNotes.Any(n => n.Key != clip.clampFrame(n.Key) || string.IsNullOrWhiteSpace(n.Value)))
        {
            throw new InvalidDataException("记录与当前动作版本不符，原文件未改动。");
        }
        m_document = doc;
    }

    public void save(int frame, string note, MotionVerdict verdict)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(frame, m_document.FirstFrame);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(frame, m_document.LastFrame);
        var notes = new SortedDictionary<int, string>(m_document.FrameNotes);
        if (string.IsNullOrWhiteSpace(note))
        {
            notes.Remove(frame);
        }
        else
        {
            notes[frame] = note;
        }
        var next = m_document with
        {
            Verdict = verdict,
            FrameNotes = notes
        };
        var json = JsonSerializer.Serialize(next, s_json);
        var folder = Path.GetDirectoryName(FilePath)!;
        Directory.CreateDirectory(folder);
        // Serialize writers to the same action and never overwrite changes made in another window.
        using var guard = new FileStream(FilePath + ".lock", FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
        if (readExisting() != m_original)
        {
            throw new IOException("另一窗口已修改此动作。请复制当前意见，重新打开后合并。");
        }
        var temp = FilePath + ".tmp";
        try
        {
            File.WriteAllText(temp, json);
            if (m_original is not null)
            {
                var backup = Path.Combine(folder, "backups", DateTime.Today.ToString("yyyy-MM-dd"), Path.GetFileName(FilePath));
                Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
                if (!File.Exists(backup))
                {
                    File.Copy(FilePath, backup);
                }
            }
            File.Move(temp, FilePath, true);
            m_original = json;
            m_document = next;
        }
        finally
        {
            File.Delete(temp);
        }
    }

    private string? readExisting()
    {
        try
        {
            return File.ReadAllText(FilePath);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }
}
