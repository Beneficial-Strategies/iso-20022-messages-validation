# caam: ATM Management

40 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caam.001.001.01` | ATM Device Report | 310 | 0 | 0 | 32 |
| ✅ | `caam.001.001.02` | ATM Device Report | 310 | 0 | 0 | 32 |
| ✅ | `caam.001.001.03` | ATM Device Report | 310 | 0 | 0 | 32 |
| ✅ | `caam.001.001.04` | ATM Device Report | 311 | 0 | 0 | 32 |
| ✅ | [`caam.001.001.05`](rules/caam.001.001.05.md) **latest** | ATM Device Report | 311 | 0 | 0 | 32 |
| ✅ | `caam.002.001.01` | ATM Device Control | 257 | 0 | 0 | 29 |
| ✅ | `caam.002.001.02` | ATM Device Control | 257 | 0 | 0 | 29 |
| ✅ | `caam.002.001.03` | ATM Device Control | 257 | 0 | 0 | 29 |
| ✅ | `caam.002.001.04` **latest** | ATM Device Control | 257 | 0 | 0 | 29 |
| ✅ | `caam.003.001.01` | ATM Key Download Request | 419 | 0 | 0 | 52 |
| ✅ | `caam.003.001.02` | ATM Key Download Request | 419 | 0 | 0 | 52 |
| ✅ | `caam.003.001.03` | ATM Key Download Request | 424 | 0 | 0 | 51 |
| ✅ | `caam.003.001.04` | ATM Key Download Request | 424 | 0 | 0 | 51 |
| ✅ | `caam.003.001.05` **latest** | ATM Key Download Request | 428 | 0 | 0 | 51 |
| ✅ | `caam.004.001.01` | ATM Key Download Response | 407 | 0 | 0 | 53 |
| ✅ | `caam.004.001.02` | ATM Key Download Response | 407 | 0 | 0 | 53 |
| ✅ | `caam.004.001.03` | ATM Key Download Response | 412 | 0 | 0 | 52 |
| ✅ | `caam.004.001.04` | ATM Key Download Response | 412 | 0 | 0 | 52 |
| ✅ | `caam.004.001.05` **latest** | ATM Key Download Response | 416 | 0 | 0 | 52 |
| ✅ | `caam.005.001.01` | ATM Diagnostic Request | 153 | 0 | 0 | 16 |
| ✅ | `caam.005.001.02` | ATM Diagnostic Request | 156 | 0 | 0 | 17 |
| ✅ | `caam.005.001.03` **latest** | ATM Diagnostic Request | 157 | 0 | 0 | 17 |
| ✅ | `caam.006.001.01` | ATM Diagnostic Response | 204 | 0 | 0 | 22 |
| ✅ | `caam.006.001.02` **latest** | ATM Diagnostic Response | 204 | 0 | 0 | 22 |
| ✅ | `caam.007.001.01` **latest** | Host To ATM Request | 157 | 0 | 0 | 17 |
| ✅ | `caam.008.001.01` **latest** | Host To ATM Acknowledgement | 153 | 0 | 0 | 16 |
| ✅ | `caam.009.001.01` | ATM Reconciliation Advice | 250 | 0 | 0 | 23 |
| ✅ | `caam.009.001.02` | ATM Reconciliation Advice | 251 | 0 | 0 | 23 |
| ✅ | `caam.009.001.03` **latest** | ATM Reconciliation Advice | 331 | 0 | 0 | 31 |
| ✅ | `caam.010.001.01` | ATM Reconciliation Acknowledgement | 197 | 0 | 0 | 22 |
| ✅ | `caam.010.001.02` | ATM Reconciliation Acknowledgement | 225 | 0 | 0 | 24 |
| ✅ | `caam.010.001.03` **latest** | ATM Reconciliation Acknowledgement | 233 | 0 | 0 | 24 |
| ✅ | `caam.011.001.01` | ATM Exception Advice | 304 | 0 | 0 | 28 |
| ✅ | `caam.011.001.02` **latest** | ATM Exception Advice | 308 | 0 | 0 | 28 |
| ✅ | `caam.012.001.01` | ATM Exception Acknowledgement | 198 | 0 | 0 | 23 |
| ✅ | `caam.012.001.02` **latest** | ATM Exception Acknowledgement | 199 | 0 | 0 | 23 |
| ✅ | `caam.013.001.01` **latest** | ATM Configuration Report | 184 | 0 | 0 | 17 |
| ✅ | `caam.014.001.01` **latest** | ATM Configuration Control | 187 | 0 | 0 | 17 |
| ✅ | `caam.015.001.01` **latest** | ATM Reconciliation Request | 215 | 0 | 0 | 19 |
| ✅ | `caam.016.001.01` **latest** | ATM Reconciliation Response | 215 | 0 | 0 | 19 |

[All areas](../MessageCoverage.md)
