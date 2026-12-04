# catp: Terminal Management

44 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `catp.001.001.01` | ATM Withdrawal Request | 555 | 0 | 0 | 51 |
| ✅ | `catp.001.001.02` | ATM Withdrawal Request | 565 | 0 | 0 | 51 |
| ✅ | `catp.001.001.03` **latest** | ATM Withdrawal Request | 579 | 0 | 0 | 51 |
| ✅ | `catp.002.001.01` | ATM Withdrawal Response | 467 | 0 | 0 | 39 |
| ✅ | `catp.002.001.02` | ATM Withdrawal Response | 465 | 0 | 0 | 39 |
| ✅ | `catp.002.001.03` **latest** | ATM Withdrawal Response | 529 | 0 | 0 | 40 |
| ✅ | `catp.003.001.01` | ATM Withdrawal Completion Advice | 491 | 0 | 0 | 41 |
| ✅ | `catp.003.001.02` | ATM Withdrawal Completion Advice | 498 | 0 | 0 | 41 |
| ✅ | `catp.003.001.03` **latest** | ATM Withdrawal Completion Advice | 523 | 0 | 0 | 41 |
| ✅ | `catp.004.001.01` | ATM Withdrawal Completion Acknowledgement | 199 | 0 | 0 | 23 |
| ✅ | `catp.004.001.02` | ATM Withdrawal Completion Acknowledgement | 200 | 0 | 0 | 23 |
| ✅ | `catp.004.001.03` **latest** | ATM Withdrawal Completion Acknowledgement | 201 | 0 | 0 | 23 |
| ✅ | `catp.005.001.01` | ATM Reject | 42 | 0 | 0 | 8 |
| ✅ | `catp.005.001.02` **latest** | ATM Reject | 42 | 0 | 0 | 8 |
| ✅ | `catp.006.001.01` | ATM Inquiry Request | 519 | 0 | 0 | 51 |
| ✅ | `catp.006.001.02` | ATM Inquiry Request | 528 | 0 | 0 | 51 |
| ✅ | `catp.006.001.03` **latest** | ATM Inquiry Request | 537 | 0 | 0 | 51 |
| ✅ | `catp.007.001.01` | ATM Inquiry Response | 411 | 0 | 0 | 34 |
| ✅ | `catp.007.001.02` | ATM Inquiry Response | 418 | 0 | 0 | 35 |
| ✅ | `catp.007.001.03` **latest** | ATM Inquiry Response | 461 | 0 | 0 | 37 |
| ✅ | `catp.008.001.01` | ATM Completion Advice | 321 | 0 | 0 | 31 |
| ✅ | `catp.008.001.02` | ATM Completion Advice | 330 | 0 | 0 | 31 |
| ✅ | `catp.008.001.03` **latest** | ATM Completion Advice | 338 | 0 | 0 | 31 |
| ✅ | `catp.009.001.01` | ATM Completion Acknowledgement | 200 | 0 | 0 | 23 |
| ✅ | `catp.009.001.02` | ATM Completion Acknowledgement | 201 | 0 | 0 | 23 |
| ✅ | `catp.009.001.03` **latest** | ATM Completion Acknowledgement | 202 | 0 | 0 | 23 |
| ✅ | `catp.010.001.01` | ATMPIN Management Request | 476 | 0 | 0 | 52 |
| ✅ | `catp.010.001.02` | ATMPIN Management Request | 485 | 0 | 0 | 52 |
| ✅ | `catp.010.001.03` **latest** | ATMPIN Management Request | 489 | 0 | 0 | 52 |
| ✅ | `catp.011.001.01` | ATMPIN Management Response | 292 | 0 | 0 | 32 |
| ✅ | `catp.011.001.02` | ATMPIN Management Response | 293 | 0 | 0 | 32 |
| ✅ | `catp.011.001.03` **latest** | ATMPIN Management Response | 295 | 0 | 0 | 32 |
| ✅ | `catp.012.001.01` | ATM Deposit Request | 545 | 0 | 0 | 52 |
| ✅ | `catp.012.001.02` **latest** | ATM Deposit Request | 585 | 0 | 0 | 53 |
| ✅ | `catp.013.001.01` | ATM Deposit Response | 438 | 0 | 0 | 40 |
| ✅ | `catp.013.001.02` **latest** | ATM Deposit Response | 534 | 0 | 0 | 43 |
| ✅ | `catp.014.001.01` | ATM Deposit Completion Advice | 502 | 0 | 0 | 42 |
| ✅ | `catp.014.001.02` **latest** | ATM Deposit Completion Advice | 566 | 0 | 0 | 43 |
| ✅ | `catp.015.001.01` | ATM Deposit Completion Acknowledgement | 203 | 0 | 0 | 23 |
| ✅ | `catp.015.001.02` **latest** | ATM Deposit Completion Acknowledgement | 204 | 0 | 0 | 23 |
| ✅ | `catp.016.001.01` | ATM Transfer Request | 632 | 0 | 0 | 58 |
| ✅ | `catp.016.001.02` **latest** | ATM Transfer Request | 646 | 0 | 0 | 58 |
| ✅ | `catp.017.001.01` | ATM Transfer Response | 534 | 0 | 0 | 48 |
| ✅ | `catp.017.001.02` **latest** | ATM Transfer Response | 601 | 0 | 0 | 49 |

[All areas](../MessageCoverage.md)
