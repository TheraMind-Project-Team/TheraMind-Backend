using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using SharedDTO.DataTransferObjects.Chatbot;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotController: ControllerBase
    {
        private readonly IChatbotService _service;

        public ChatbotController(IChatbotService service)
        {
            _service = service;
        }

        // =========================
        //  GET ALL BY PATIENT
        // =========================
        // GET: api/chatbot/patient/5
        [HttpGet("patient/{patientId:int}")]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            var result = await _service.GetByPatientIdAsync(patientId);
            return Ok(result);
        }

        // =========================
        //  GET BY ID
        // =========================
        // GET: api/chatbot/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // =========================
        //  CREATE
        // =========================
        // POST: api/chatbot
        [HttpPost]
        public async Task<IActionResult> Create(CreateChatbotDTO dto)
        {
            var id = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id },
                id);
        }

        // =========================
        //  UPDATE
        // =========================
        // PUT: api/chatbot/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateChatbotDTO dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (!updated)
                return NotFound();

            return NoContent();
        }

        // =========================
        //  DELETE
        // =========================
        // DELETE: api/chatbot/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
