using HECSFramework.Core;

namespace Strategies
{
    [Documentation(Doc.Strategy, "CompareIntGenericNode with two generic attributes")]
    public class CompareIntLessGenericNode : DilemmaDecision
    {
        [Connection(ConnectionPointType.In, "<int> A base")]
        public GenericNode<int> A;
        [Connection(ConnectionPointType.In, "<int> B target value")]
        public GenericNode<int> B;
        public override string TitleOfNode { get; } = "CompareIntLessGenericNode";
        protected override void Run(Entity entity)
        {
            if (A.Value(entity) < B.Value(entity))
            {
                Positive.Execute(entity);
                return;
            }
            else
            {
                Negative.Execute(entity);
                return;
            }
        }
    }
}
