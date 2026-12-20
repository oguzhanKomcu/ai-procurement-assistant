using AIProcurementAssistant.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.Services.Assistant; 

 public interface IAssistantService
{

    Task<Result<AssistantAnswer>> AskAsync(string question, CancellationToken cancellationToken = default);
}
