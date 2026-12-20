using System;
using TMPro;
using UnityEngine;

// StudyTimeRow.cs: one study session in the window: from, to, and a delete button.
public class StudyTimeRow : MonoBehaviour
{
    [SerializeField] TMP_InputField from, to;
    [SerializeField] Color okColor, badColor;

    public event Action Saved;
    DayOfWeek day;
    int slot;

    void Awake()
    {
        from.onValueChanged.AddListener(_ => AddColon(from));
        to.onValueChanged.AddListener(_ => AddColon(to));
    }

    // 1630 becomes 16:30 while typing
    static void AddColon(TMP_InputField field)
    {
        string digits = field.text.Replace(":", "");
        string shown = digits.Length > 2 ? digits.Insert(2, ":") : digits;
        if (shown == field.text) return;
        field.SetTextWithoutNotify(shown);
        field.caretPosition = shown.Length;
    }

    public void Show(DayOfWeek newDay, int newSlot)
    {
        day = newDay;
        slot = newSlot;
        bool set = Services.Study.TryGet(day, slot, out int f, out int t);
        from.text = set ? Format(f) : "";
        to.text = set ? Format(t) : "";
        Paint(true);
    }

    public void Edited()                     // both fields: On End Edit → StudyTimeRow.Edited
    {
        if (from.text == "" || to.text == "") return;     // not finished yet
        bool ok = TryParse(from.text, out int f) && TryParse(to.text, out int t)
                  && Services.Study.TrySet(day, slot, f, t);
        if (ok) { Show(day, slot); Saved?.Invoke(); }
        else Paint(false);
    }

    public void Delete()                     // the X button: On Click () → StudyTimeRow.Delete
    {
        Services.Study.Clear(day, slot);
        Show(day, slot);
        Saved?.Invoke();
    }

    void Paint(bool ok) => from.textComponent.color = to.textComponent.color = ok ? okColor : badColor;

    static string Format(int minutes) => $"{minutes / 60 % 24:00}:{minutes % 60:00}";

    // "16", "1630" and "16:30" all work
    static bool TryParse(string text, out int minutes)
    {
        minutes = 0;
        string digits = text.Replace(":", "").Trim();
        if (digits.Length == 0 || digits.Length > 4) return false;
        foreach (char c in digits) if (c < '0' || c > '9') return false;
        int n = int.Parse(digits);
        int h = digits.Length <= 2 ? n : n / 100, m = digits.Length <= 2 ? 0 : n % 100;
        minutes = h * 60 + m;
        return h < 24 && m < 60;
    }
}
