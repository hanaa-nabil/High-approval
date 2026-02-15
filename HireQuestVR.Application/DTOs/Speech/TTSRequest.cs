using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HireQuestVR.Application.DTOs.Speech
{
    public class TTSRequest
    {
        public string Text { get; set; }
        public string VoiceId { get; set; }
    }
}
