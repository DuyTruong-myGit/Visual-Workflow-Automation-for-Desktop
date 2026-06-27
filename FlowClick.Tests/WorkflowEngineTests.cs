using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FlowClick.Core.Interfaces;
using FlowClick.Core.Models;
using FlowClick.Core.Steps;
using FlowClick.Engine;
using FlowClick.Engine.Persistence;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FlowClick.Tests
{
    public class WorkflowEngineTests
    {
        [Fact]
        public async Task RunAsync_ExecutesAllStepsForAllCodes()
        {
            // Arrange
            var mockInputSimulator = new Mock<IInputSimulator>();
            var mockLogger = new Mock<ILogger<WorkflowEngine>>();

            var engine = new WorkflowEngine(mockInputSimulator.Object, mockLogger.Object);

            var step1Mock = new Mock<WorkflowStep>();
            step1Mock.Setup(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()))
                     .Returns(Task.CompletedTask);
            step1Mock.Object.Name = "Step 1";
            step1Mock.Object.Enabled = true;
            step1Mock.Object.DelayAfterMs = 0;

            var step2Mock = new Mock<WorkflowStep>();
            step2Mock.Setup(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()))
                     .Returns(Task.CompletedTask);
            step2Mock.Object.Name = "Step 2";
            step2Mock.Object.Enabled = true;
            step2Mock.Object.DelayAfterMs = 0;

            var profile = new Profile
            {
                Name = "Test Profile",
                Steps = new List<WorkflowStep> { step1Mock.Object, step2Mock.Object }
            };

            var codes = new List<string> { "CODE1", "CODE2" };

            // Act
            await engine.RunAsync(profile, codes, CancellationToken.None);

            // Assert
            step1Mock.Verify(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()), Times.Exactly(2));
            step2Mock.Verify(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()), Times.Exactly(2));
        }

        [Fact]
        public async Task RunAsync_CanBeCancelled()
        {
            // Arrange
            var mockInputSimulator = new Mock<IInputSimulator>();
            var mockLogger = new Mock<ILogger<WorkflowEngine>>();

            var engine = new WorkflowEngine(mockInputSimulator.Object, mockLogger.Object);

            var stepMock = new Mock<WorkflowStep>();
            stepMock.Setup(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()))
                    .Returns(Task.CompletedTask);
            stepMock.Object.Name = "Step 1";
            stepMock.Object.Enabled = true;
            stepMock.Object.DelayAfterMs = 0;

            var profile = new Profile
            {
                Name = "Test Profile",
                Steps = new List<WorkflowStep> { stepMock.Object }
            };

            var codes = new List<string> { "CODE1", "CODE2", "CODE3" };
            var cts = new CancellationTokenSource();

            // Cancel after first execution
            engine.StepCompleted += (code, success, error) =>
            {
                if (code == "CODE1")
                {
                    cts.Cancel();
                }
            };

            // Act
            await engine.RunAsync(profile, codes, cts.Token);

            // Assert
            stepMock.Verify(s => s.ExecuteAsync(It.IsAny<IExecutionContext>()), Times.Exactly(1));
        }

        [Fact]
        public void ProfileSerialization_SavesAndLoadsPolymorphicSteps()
        {
            // Arrange
            var profile = new Profile
            {
                Name = "Complex Profile",
                Steps = new List<WorkflowStep>
                {
                    new ClickStep { Name = "Click Input", X = 100, Y = 200, ClickType = MouseClickType.LeftClick, DelayAfterMs = 50 },
                    new SetClipboardStep { Name = "Set Code", TextTemplate = "{code}" },
                    new KeyPressStep { Name = "Paste", KeyCombination = "ctrl+v" },
                    new DelayStep { Name = "Delay", IsRandom = true, MinDelayMs = 500, MaxDelayMs = 1500 }
                }
            };

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

            // Act
            string json = JsonSerializer.Serialize(profile, options);
            var deserialized = JsonSerializer.Deserialize<Profile>(json, options);

            // Assert
            Assert.NotNull(deserialized);
            Assert.Equal(profile.Name, deserialized.Name);
            Assert.Equal(4, deserialized.Steps.Count);

            Assert.IsType<ClickStep>(deserialized.Steps[0]);
            var clickStep = (ClickStep)deserialized.Steps[0];
            Assert.Equal(100, clickStep.X);
            Assert.Equal(200, clickStep.Y);

            Assert.IsType<SetClipboardStep>(deserialized.Steps[1]);
            Assert.IsType<KeyPressStep>(deserialized.Steps[2]);

            Assert.IsType<DelayStep>(deserialized.Steps[3]);
            var delayStep = (DelayStep)deserialized.Steps[3];
            Assert.True(delayStep.IsRandom);
            Assert.Equal(500, delayStep.MinDelayMs);
            Assert.Equal(1500, delayStep.MaxDelayMs);
        }
    }
}
