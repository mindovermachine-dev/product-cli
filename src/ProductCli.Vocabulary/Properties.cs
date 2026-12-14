using DecisionDriven;
using DecisionDriven.Ledger.ProductCli;

// ADR-0018 D6: the kind records, their value records and the values they carry are the domain model.
[assembly: DomainModel("ProductCli.Vocabulary.Kinds", typeof(NodeKinds.KindModel))]
