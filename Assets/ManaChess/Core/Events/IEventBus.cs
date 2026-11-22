using System;

namespace ManaChess.Core
{
    public interface IEventBus
    {
        /// <summary>
        /// Contract for subscribing to and publishing game events. Depend on this instead of EventBus so modules stay decoupled.
        /// 订阅和发送游戏 event 的合约。依赖它而不是 EventBus，模块之间才能保持解耦。
        /// </summary>
        /// <param name="handler"></param>
        /// <typeparam name="T"></typeparam>
        void Subscribe<T>(Action<T> handler) where T : struct;
        
        void Unsubscribe<T>(Action<T> handler) where T : struct;
        
        void Publish<T>(T gameEvent) where T : struct;
    }
}