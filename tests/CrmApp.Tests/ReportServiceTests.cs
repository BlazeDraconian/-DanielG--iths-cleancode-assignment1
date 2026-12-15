using CrmApp;

namespace CrmApp.Tests;

[Fact]
public void Stats_groups_by_status_and_shows_count_and_average()
{
    Assert.Equal("Active: 2 st, snitt 150\nLead: 1 st, snitt 50\nLost: 1 st, snitt 10\n", _reports.Stats());
}
