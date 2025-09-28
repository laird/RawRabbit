using System;
using System.Linq;
using System.Reflection;
using MessagePack;
using RawRabbit.Serialization;

namespace RawRabbit.Enrichers.MessagePack
{
	internal class MessagePackSerializerWorker : ISerializer
	{
		public string ContentType => "application/x-messagepack";
		private readonly MethodInfo _deserializeType;
		private readonly MethodInfo _serializeType;

		public MessagePackSerializerWorker(MessagePackFormat format)
		{
			// In MessagePack v2, LZ4MessagePackSerializer was removed
			// Use MessagePackSerializer with options instead
			var tp = typeof(MessagePackSerializer);

			_deserializeType = tp
				.GetMethod(nameof(MessagePackSerializer.Deserialize), new[] { typeof(byte[]), typeof(MessagePackSerializerOptions) });
			_serializeType = tp
				.GetMethods()
				.FirstOrDefault(s => s.Name == nameof(MessagePackSerializer.Serialize) && s.ReturnType == typeof(byte[]) && s.GetParameters().Length == 2);
		}

		public byte[] Serialize(object obj)
		{
			if (obj == null)
				throw new ArgumentNullException();

			return (byte[])_serializeType
				.MakeGenericMethod(obj.GetType())
				.Invoke(null, new[] { obj, MessagePackSerializerOptions.Standard });
		}

		public object Deserialize(Type type, byte[] bytes)
		{
			return _deserializeType.MakeGenericMethod(type)
				.Invoke(null, new object[] { bytes, MessagePackSerializerOptions.Standard });
		}

		public TType Deserialize<TType>(byte[] bytes)
		{
			return MessagePackSerializer.Deserialize<TType>(bytes, MessagePackSerializerOptions.Standard);
		}
	}
}
