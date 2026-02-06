using Microsoft.AspNetCore.Mvc;
using MiniShop.Api.Models;

namespace MiniShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CryptoController : ControllerBase
{
    [HttpPost("encrypt")]
    public ActionResult<string> Encrypt([FromBody] CryptoRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Text)) return BadRequest("Text is required.");
        return Ok(Caesar(req.Text, req.Shift));
    }

    [HttpPost("decrypt")]
    public ActionResult<string> Decrypt([FromBody] CryptoRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Text)) return BadRequest("Text is required.");
        return Ok(Caesar(req.Text, -req.Shift));
    }

    private static string Caesar(string input, int shift)
    {
        shift %= 26;

        char ShiftChar(char c, char a)
        {
            int offset = c - a;
            int shifted = (offset + shift) % 26;
            if (shifted < 0) shifted += 26;
            return (char)(a + shifted);
        }

        return new string(input.Select(c =>
        {
            if (c is >= 'a' and <= 'z') return ShiftChar(c, 'a');
            if (c is >= 'A' and <= 'Z') return ShiftChar(c, 'A');
            return c; // keep spaces/symbols
        }).ToArray());
    }
}
