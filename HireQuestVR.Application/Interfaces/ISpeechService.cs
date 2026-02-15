
using HireQuestVR.Application.DTOs.Speech;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.Interfaces
{

    public interface ISpeechService
    {
        Task<byte[]> ConvertTextToSpeechAsync(string text, string voiceId);
        Task<string> ConvertSpeechToTextAsync(IFormFile audioFile);
        List<VoiceInfo> GetAvailableVoices();
    }
}
