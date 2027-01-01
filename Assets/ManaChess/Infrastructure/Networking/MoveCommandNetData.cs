using ManaChess.Core;
using Unity.Netcode;
    
public struct MoveCommandNetData : INetworkSerializable
{
    public Team Issuer;
    public int PieceIdValue;
    public int Row;
    public int Col;
    public bool HasPromotion;
    public PieceType PromoteTo;

    public static MoveCommandNetData FromCommand(MoveCommand command)
    {
        bool hasPromotion = command.PromoteTo.HasValue;
        PieceType promotoTo;

        if (hasPromotion)
        {
            promotoTo = command.PromoteTo.Value;
        }
        else
        {
            promotoTo = default;
        }

        return new MoveCommandNetData
        {
            Issuer = command.Issuer,
            PieceIdValue = command.PieceId.Value,
            Row = command.To.Row,
            Col = command.To.Col,
            HasPromotion = command.PromoteTo.HasValue,
            PromoteTo = promotoTo
            
        };
    } 

    public MoveCommand ToCommand()
    {
        PieceType? promotoTo;

        if (HasPromotion)
        {
            promotoTo = PromoteTo;
        }
        else
        {
            promotoTo = null;
        }

        return new MoveCommand(
            Issuer,
            new PieceId(PieceIdValue),
            new Position(Row, Col),
            promotoTo
        );
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Issuer);
        serializer.SerializeValue(ref PieceIdValue);
        serializer.SerializeValue(ref Row);
        serializer.SerializeValue(ref Col);
        serializer.SerializeValue(ref HasPromotion);
        serializer.SerializeValue(ref PromoteTo);
    }
}