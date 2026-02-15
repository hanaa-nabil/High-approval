using HireQuestVR.Application.DTOs.Speech;
using HireQuestVR.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HireQuestVR.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpeechController : ControllerBase
    {
        private readonly ISpeechService _speechService;

        public SpeechController(ISpeechService speechService)
        {
            _speechService = speechService;
        }

        [HttpGet("voices")]
        public ActionResult<VoiceListResponse> GetVoices()
        {
            var voices = _speechService.GetAvailableVoices();
            return Ok(new VoiceListResponse { Voices = voices });
        }

        [HttpPost("Text-To-Speech")]
        public async Task<ActionResult> TextToSpeech([FromBody] TTSRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Text))
                return BadRequest("Text is required");

            if (string.IsNullOrWhiteSpace(request.VoiceId))
                return BadRequest("VoiceId is required");

            try
            {
                var audioBytes = await _speechService.ConvertTextToSpeechAsync(request.Text, request.VoiceId);

                if (audioBytes == null || audioBytes.Length == 0)
                {
                    return StatusCode(500, new { error = "Received empty audio data from service" });
                }

                return File(audioBytes, "audio/mpeg", "speech.mp3");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpPost("Speech-To-Text")]
        public async Task<ActionResult> SpeechToText( IFormFile audio)
        {
            if (audio == null || audio.Length == 0)
                return BadRequest("Audio file is required");

            try
            {
                var transcribedText = await _speechService.ConvertSpeechToTextAsync(audio);
                return Ok(new { text = transcribedText });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
