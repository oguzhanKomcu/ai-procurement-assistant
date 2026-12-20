using AIProcurementAssistant.Application.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.Services.Assistant; 

 public interface IAssistantService
{

    Task<Result<string>> AskAsync(string question, CancellationToken cancellationToken = default);
}
