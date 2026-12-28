using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using Cybertrap.Content.Commands;
using Cybertrap.Core.Commands;

namespace Cybertrap.Session.Network
{
    /// <summary>
    /// The bytes of the messages: one byte for the kind, then the body. What comes from the network is
    /// not trusted: reading says no instead of throwing.
    /// </summary>
    public static class NetworkMessages
    {
        private const int HeaderLength = 1;

        public static byte[] Join(int protocolVersion, ActorRole role)
        {
            return Message(MessageKind.Join, protocolVersion + " " + role);
        }

        public static byte[] Refused(string reason)
        {
            return Message(MessageKind.Refused, reason);
        }

        public static byte[] Snapshot(string save)
        {
            using var message = new MemoryStream();
            message.WriteByte((byte)MessageKind.Snapshot);
            using (var compressed = new GZipStream(message, CompressionLevel.Fastest, true))
            {
                byte[] text = Encoding.UTF8.GetBytes(save);
                compressed.Write(text, 0, text.Length);
            }

            return message.ToArray();
        }

        public static byte[] Command(Actor actor, ICommand command)
        {
            var arguments = new CommandArguments();
            command.WriteArguments(arguments);
            var record = new CommandRecord(
                0, 0, actor, command.TypeId, command.DurationGameSeconds, arguments.Entries);
            return Message(MessageKind.Command, CommandJournalJson.Write(new[] { record }));
        }

        public static bool TryReadKind(byte[] message, out MessageKind kind)
        {
            kind = default;
            if (message == null || message.Length < HeaderLength)
            {
                return false;
            }

            kind = (MessageKind)message[0];
            return Enum.IsDefined(typeof(MessageKind), kind);
        }

        public static string ReadText(byte[] message)
        {
            return Encoding.UTF8.GetString(message, HeaderLength, message.Length - HeaderLength);
        }

        public static bool TryReadJoin(byte[] message, out int protocolVersion, out ActorRole role)
        {
            protocolVersion = 0;
            role = default;
            string[] parts = ReadText(message).Split(' ');

            // The name must be spelt exactly: Enum.TryParse alone would also accept a number.
            return parts.Length == 2 && int.TryParse(parts[0], out protocolVersion)
                   && Enum.TryParse(parts[1], out role) && role.ToString() == parts[1];
        }

        public static bool TryReadSnapshot(byte[] message, out string save)
        {
            save = null;
            try
            {
                using var body = new MemoryStream(message, HeaderLength, message.Length - HeaderLength);
                using var reader = new StreamReader(new GZipStream(body, CompressionMode.Decompress), Encoding.UTF8);
                save = reader.ReadToEnd();
                return true;
            }
            // .NET and the Mono of the engine do not throw the same one.
            catch (Exception exception) when (exception is InvalidDataException || exception is IOException)
            {
                return false;
            }
        }

        public static bool TryReadCommand(byte[] message, out CommandRecord record)
        {
            record = default;
            if (!CommandJournalJson.TryRead(ReadText(message), out List<CommandRecord> records, out _)
                || records.Count != 1)
            {
                return false;
            }

            record = records[0];
            return true;
        }

        private static byte[] Message(MessageKind kind, string text)
        {
            var message = new byte[HeaderLength + Encoding.UTF8.GetByteCount(text)];
            message[0] = (byte)kind;
            Encoding.UTF8.GetBytes(text, 0, text.Length, message, HeaderLength);
            return message;
        }
    }
}
