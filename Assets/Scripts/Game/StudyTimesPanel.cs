using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// StudyTimesPanel.cs: the study times window on Home. Pick a day, then type its study times.
public class StudyTimesPanel : MonoBehaviour
{
    [SerializeField] Button dayTemplate;     // turned off in the scene, copied 7 times
    [SerializeField] StudyTimeRow[] rows;    // three rows: from, to, delete
    [SerializeField] TMP_Text totalLabel;    // "Weekly total: 12 h"
    [SerializeField] Color onColor, offColor;

    readonly Button[] days = new Button[7];
    DayOfWeek day;
    bool changed;

    void Awake()
    {
        for (int i = 0; i < 7; i++)
        {
            var d = (DayOfWeek)i;
            days[i] = Copy(dayTemplate, d.ToString().Substring(0, 3), () => day = d);
        }
        foreach (var row in rows) row.Saved += () => { changed = true; ShowTotal(); };
    }

    void OnEnable()
    {
        day = DateTime.Now.DayOfWeek;
        Show();
    }

    void OnDisable()                         // the window closed: report and sync once, not on every tap
    {
        if (!changed) return;
        changed = false;
        Count(out int studyDays, out int minutes);
        Services.Analytics.StudyScheduleSet(studyDays, Mathf.RoundToInt(minutes / 60f));
        _ = Services.Save.PushAsync();
    }

    public void CopyToAll()                  // On Click () → StudyTimesPanel.CopyToAll
    {
        Services.Study.CopyToAllDays(day);
        changed = true;
        ShowTotal();
    }

    Button Copy(Button template, string text, Action onTap)
    {
        var b = Instantiate(template, template.transform.parent);
        b.GetComponentInChildren<TMP_Text>().text = text;
        b.onClick.AddListener(() =>
        {
            onTap();
            Services.Haptics.Play(Haptic.Tap);   // created in code, so ButtonHaptics doesn't know it
            Show();
        });
        b.gameObject.SetActive(true);
        return b;
    }

    void Show()
    {
        for (int i = 0; i < 7; i++) days[i].image.color = (int)day == i ? onColor : offColor;
        for (int i = 0; i < rows.Length; i++) rows[i].Show(day, i);
        ShowTotal();
    }

    void ShowTotal()
    {
        Count(out _, out int minutes);
        totalLabel.text = $"Weekly total: {minutes / 60f:0.#} h";
    }

    static void Count(out int studyDays, out int minutes)
    {
        studyDays = minutes = 0;
        for (int i = 0; i < 7; i++)
        {
            int n = Services.Study.MinutesOn((DayOfWeek)i);
            minutes += n;
            if (n > 0) studyDays++;
        }
    }
}
