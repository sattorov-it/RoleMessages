using System.Net;
using Application.Common;
using Application.DTOs;
using Application.Services;
using Domain.Enums;
using Xunit;

namespace Tests;

public class MessageAccessTests
{
    private readonly FakeNotifier _notifier = new();
    private readonly MessageService _service;

    public MessageAccessTests()
    {
        _service = new MessageService(new FakeMessages(), new FakeUsers(), new FakeNotifications(), new FakeAudit(), _notifier);
    }

    private async Task<Guid> Send(MessageType type)
    {
        var dto = new CreateMessageDto { Subject = "Secret", Content = "Text", MessageType = type, RecipientIds = new() { "recipient" } };
        var result = await _service.CreateMessageAsync("sender", dto, default);
        return result.Data!.Id;
    }

    [Fact]
    public async Task Stranger_cannot_read_private_message()
    {
        var id = await Send(MessageType.Private);
        var result = await _service.GetMessageByIdAsync("stranger", id, default);
        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        Assert.Null(result.Data);
    }

    [Fact]
    public async Task Participants_can_read_private_message()
    {
        var id = await Send(MessageType.Private);
        Assert.True((await _service.GetMessageByIdAsync("sender", id, default)).Success);
        Assert.True((await _service.GetMessageByIdAsync("recipient", id, default)).Success);
    }

    [Fact]
    public async Task Stranger_sees_only_neutral_record_in_feed()
    {
        await Send(MessageType.Private);
        var item = (await _service.GetFeedAsync("stranger", new PageQuery(), default)).Data!.Items.Single();
        Assert.Equal("Конфиденциальное сообщение", item.Title);
        Assert.Null(item.Id);
        Assert.Null(item.Content);
        Assert.Null(item.SenderName);
        Assert.Null(item.CreatedAt);
    }

    [Fact]
    public async Task Everyone_can_read_announcement()
    {
        var id = await Send(MessageType.Announcement);
        Assert.True((await _service.GetMessageByIdAsync("stranger", id, default)).Success);
    }

    [Fact]
    public async Task Private_message_is_pushed_only_to_recipient()
    {
        await Send(MessageType.Private);
        Assert.Equal(new[] { "recipient" }, _notifier.MessageTargets);
    }

    [Fact]
    public async Task Stranger_cannot_delete_or_mark_as_read()
    {
        var id = await Send(MessageType.Private);
        Assert.Equal(HttpStatusCode.Forbidden, (await _service.DeleteMessageAsync("stranger", id, default)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await _service.MarkAsReadAsync("stranger", id, default)).StatusCode);
    }

    [Fact]
    public async Task Group_message_needs_two_recipients()
    {
        var dto = new CreateMessageDto { Subject = "S", Content = "C", MessageType = MessageType.Group, RecipientIds = new() { "recipient" } };
        Assert.Equal(HttpStatusCode.BadRequest, (await _service.CreateMessageAsync("sender", dto, default)).StatusCode);
    }
}
