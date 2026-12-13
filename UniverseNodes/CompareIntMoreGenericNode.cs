using HECSFramework.Core;

namespace Strategies
{
    [Documentation(Doc.Strategy, "Compares two int values given by generic nodes: Positive when A is more than B (A > B), Negative otherwise. Next to CompareIntGenericNode (A == B) and CompareIntLessGenericNode (A < B); a counter against another counter, such as a full sack, needs no node of its own")]
    public class CompareIntMoreGenericNode : DilemmaDecision
    {
        [Connection(ConnectionPointType.In, "<int> A base")]
        public GenericNode<int> A;
        [Connection(ConnectionPointType.In, "<int> B target value")]
        public GenericNode<int> B;
        public override string TitleOfNode { get; } = "CompareIntMoreGenericNode";
        protected override void Run(Entity entity)
        {
            if (A.Value(entity) > B.Value(entity))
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
