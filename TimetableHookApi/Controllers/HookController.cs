using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Contexts;
using TimetableHookApi.Models;

namespace TimetableHookApi.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/json")]
public class HookController(HookContext ctx) : ControllerBase
{
    [HttpPost("Pending")]
    [Authorize("ApiToken")]
    public IActionResult Post()
    {
        var pendingHookModel = new PendingHookModel
        {
            Id = Guid.NewGuid()
        };
        ctx.PendingHooks.Add(pendingHookModel);
        ctx.SaveChanges();
        return Ok(pendingHookModel);
    }
    
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] HookModel model)
    {
        var first = await ctx.PendingHooks.FirstOrDefaultAsync(h => h.Id == model.Id);
        if (first is null)
            return Unauthorized();

        await ctx.Hook.AddAsync(model);
        ctx.PendingHooks.Remove(first);
        await ctx.SaveChangesAsync();
        
        return Ok(model);
    }

    [HttpGet]
    [Authorize("ApiToken")]
    public async Task<IActionResult> Get()
    {
        var listPendingHook = ctx.PendingHooks.ToList();
        var listHook = ctx.Hook.ToList();
        
        return Ok(new { PendingHooks = listPendingHook, Hooks = listHook });
    }
    
    [HttpPut]
    public async Task<IActionResult> Put([FromBody] HookModel model)
    {
        var first = await ctx.Hook.FirstOrDefaultAsync(hm => hm.Id == model.Id);
        if (first is null)
            return Unauthorized();

        first.Secret = model.Secret;
        ctx.Hook.Update(first);
        await ctx.SaveChangesAsync();
        
        return Ok(model);
    }
    
    [HttpDelete]
    public async Task<IActionResult> Delete([FromBody] PendingHookModel model)
    {
        var first = await ctx.Hook.FirstOrDefaultAsync(h => h.Id == model.Id);
        if (first is null)
            return NotFound();

        ctx.Hook.Remove(first);
        await ctx.SaveChangesAsync();
        
        return NoContent();
    }
}