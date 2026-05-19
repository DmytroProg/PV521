using DictionaryApp.Core.Models;
using DictionaryApp.Storage;
using Microsoft.AspNetCore.Mvc;

namespace DictionaryApp.Web.Controllers;

// https://localhost:5000/

[ApiController]
[Route("api/v1/dictionaries")]
public class DictionaryController : ControllerBase
{
    private readonly DataContext _context;

    public DictionaryController()
    {
        _context = new DataContext();
    }

    [HttpGet]
    public IActionResult Get()
    {
        var dictionaries = _context.Dictionaries.ToList();
        return Ok(dictionaries);
    }
    
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var dictionary = _context.Dictionaries.Find(id);
        return Ok(dictionary);
    }
    
    [HttpPost]
    public IActionResult Post(DictionaryItem dictionaryItem)
    {
        _context.Dictionaries.Add(dictionaryItem);
        
        _context.SaveChanges();
        
        return Ok();
    }

    [HttpPut]
    public IActionResult Put(DictionaryItem dictionaryItem)
    {
        _context.Update(dictionaryItem);
        _context.SaveChanges();
        
        return Ok();
    }

    // https://localhost:5000/api/v1/dictionaries/{int}
    
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var entity = _context.Dictionaries.Find(id);
        _context.Remove(entity);
        
        _context.SaveChanges();
        
        return Ok();
    }
}