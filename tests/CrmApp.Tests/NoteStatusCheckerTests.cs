using CrmApp;

namespace CrmApp.Tests;

public class NoteStatusCheckerTests
{
    private class FakeClock : IClock
    {
        public DateTime Now { get; set; }
    }

    private static NoteStatusChecker CheckerAt(DateTime now) =>
        new(new FakeClock { Now = now });

    private static readonly DateTime Today10 = new(2026, 12, 15, 10, 0, 0);

    [Fact]
    public void Note_due_yesterday_and_not_done_is_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 14) };

        Assert.True(CheckerAt(Today10).IsOverdue(note));
    }

    [Fact]
    public void Note_due_yesterday_but_done_is_not_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 14), Done = true };

        Assert.False(CheckerAt(Today10).IsOverdue(note));
    }

    [Fact]
    public void Note_due_tomorrow_is_not_overdue()
    {
        var note = new Note { Due = new DateTime(2026, 12, 16) };

        Assert.False(CheckerAt(Today10).IsOverdue(note));
    }

    [Fact]
    public void Note_due_today_is_overdue_later_the_same_day()
    {
        var note = new Note { Due = new DateTime(2026, 12, 15) };

        Assert.True(CheckerAt(Today10).IsOverdue(note));
    }

    [Fact]
    public void SystemClock_returns_the_current_time()
    {
        var difference = DateTime.Now - new SystemClock().Now;

        Assert.True(Math.Abs(difference.TotalSeconds) < 5);
    }
}
