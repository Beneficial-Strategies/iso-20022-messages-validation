# caaa: Acceptor to Acquirer Card Transactions

295 messages, every one with a validator. *Checks* are everything enforced on an instance of the message, by its validator or by the types of what it holds, down through every component
and choice beneath it (a choice counts every variant, a collection one item): mandatory members, multiplicities, lengths, formats, code sets, the choice of a variant, and the rules of the specification.
*Of them rules* are the rules of the specification among the checks. *Delegated to the caller* are the rules and guidelines that the message cannot decide: each is given to a delegate of the validation context, and nothing is reported until the caller supplies one. *Not enforced* are what is left that no check can express, each with its reason in
[KnownRuleChallenges](../KnownRuleChallenges.md). The newest version of each message is marked **latest**. `tools/message_rules.py <interface>` lists the checks of any message one by one;
a message with a link has them written out.

| | Message | Name | Checks | Of them rules | Delegated to the caller | Not enforced |
|:-:|---|---|--:|--:|--:|--:|
| ✅ | `caaa.001.001.01` | Acceptor Authorisation Request | 347 | 0 | 0 | 0 |
| ✅ | `caaa.001.001.02` | Acceptor Authorisation Request | 388 | 0 | 0 | 0 |
| ✅ | `caaa.001.001.03` | Acceptor Authorisation Request | 1,393 | 0 | 0 | 0 |
| ✅ | `caaa.001.001.04` | Acceptor Authorisation Request | 1,536 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.05` | Acceptor Authorisation Request | 1,676 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.06` | Acceptor Authorisation Request | 1,694 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.07` | Acceptor Authorisation Request | 2,028 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.08` | Acceptor Authorisation Request | 1,343 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.09` | Acceptor Authorisation Request | 2,018 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.10` | Acceptor Authorisation Request | 2,049 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.11` | Acceptor Authorisation Request | 2,059 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.12` | Acceptor Authorisation Request | 2,120 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.13` | Acceptor Authorisation Request | 2,466 | 0 | 1 | 0 |
| ✅ | `caaa.001.001.14` | Acceptor Authorisation Request | 3,658 | 4 | 8 | 0 |
| ✅ | `caaa.001.001.15` **latest** | Acceptor Authorisation Request | 3,796 | 4 | 8 | 0 |
| ✅ | `caaa.002.001.01` | Acceptor Authorisation Response | 299 | 0 | 0 | 0 |
| ✅ | `caaa.002.001.02` | Acceptor Authorisation Response | 206 | 0 | 0 | 0 |
| ✅ | `caaa.002.001.03` | Acceptor Authorisation Response | 256 | 0 | 0 | 0 |
| ✅ | `caaa.002.001.04` | Acceptor Authorisation Response | 367 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.05` | Acceptor Authorisation Response | 398 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.06` | Acceptor Authorisation Response | 401 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.07` | Acceptor Authorisation Response | 420 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.08` | Acceptor Authorisation Response | 683 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.09` | Acceptor Authorisation Response | 2,191 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.10` | Acceptor Authorisation Response | 2,218 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.11` | Acceptor Authorisation Response | 2,220 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.12` | Acceptor Authorisation Response | 2,281 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.13` | Acceptor Authorisation Response | 2,631 | 0 | 1 | 0 |
| ✅ | `caaa.002.001.14` | Acceptor Authorisation Response | 2,632 | 0 | 2 | 0 |
| ✅ | `caaa.002.001.15` **latest** | Acceptor Authorisation Response | 2,770 | 0 | 2 | 0 |
| ✅ | `caaa.003.001.01` | Acceptor Completion Advice | 307 | 0 | 0 | 0 |
| ✅ | `caaa.003.001.02` | Acceptor Completion Advice | 347 | 0 | 0 | 0 |
| ✅ | `caaa.003.001.03` | Acceptor Completion Advice | 1,318 | 0 | 0 | 0 |
| ✅ | `caaa.003.001.04` | Acceptor Completion Advice | 1,392 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.05` | Acceptor Completion Advice | 1,527 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.06` | Acceptor Completion Advice | 1,542 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.07` | Acceptor Completion Advice | 2,052 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.08` | Acceptor Completion Advice | 1,366 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.09` | Acceptor Completion Advice | 2,040 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.10` | Acceptor Completion Advice | 2,071 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.11` | Acceptor Completion Advice | 2,081 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.12` | Acceptor Completion Advice | 2,142 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.13` | Acceptor Completion Advice | 2,483 | 0 | 1 | 0 |
| ✅ | `caaa.003.001.14` | Acceptor Completion Advice | 3,675 | 4 | 8 | 0 |
| ✅ | `caaa.003.001.15` **latest** | Acceptor Completion Advice | 3,813 | 4 | 8 | 0 |
| ✅ | `caaa.004.001.01` | Acceptor Completion Advice Response | 260 | 0 | 0 | 0 |
| ✅ | `caaa.004.001.02` | Acceptor Completion Advice Response | 168 | 0 | 0 | 0 |
| ✅ | `caaa.004.001.03` | Acceptor Completion Advice Response | 177 | 0 | 0 | 0 |
| ✅ | `caaa.004.001.04` | Acceptor Completion Advice Response | 213 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.05` | Acceptor Completion Advice Response | 229 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.06` | Acceptor Completion Advice Response | 230 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.07` | Acceptor Completion Advice Response | 251 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.08` | Acceptor Completion Advice Response | 1,398 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.09` | Acceptor Completion Advice Response | 1,433 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.10` | Acceptor Completion Advice Response | 1,422 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.11` | Acceptor Completion Advice Response | 1,390 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.12` | Acceptor Completion Advice Response | 1,599 | 0 | 1 | 0 |
| ✅ | `caaa.004.001.13` | Acceptor Completion Advice Response | 1,600 | 0 | 2 | 0 |
| ✅ | `caaa.004.001.14` **latest** | Acceptor Completion Advice Response | 1,603 | 0 | 2 | 0 |
| ✅ | `caaa.005.001.01` | Acceptor Cancellation Request | 249 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.02` | Acceptor Cancellation Request | 287 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.03` | Acceptor Cancellation Request | 299 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.04` | Acceptor Cancellation Request | 346 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.05` | Acceptor Cancellation Request | 392 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.06` | Acceptor Cancellation Request | 405 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.07` | Acceptor Cancellation Request | 966 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.08` | Acceptor Cancellation Request | 972 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.09` | Acceptor Cancellation Request | 1,526 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.10` | Acceptor Cancellation Request | 1,561 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.11` | Acceptor Cancellation Request | 1,552 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.12` | Acceptor Cancellation Request | 1,520 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.13` | Acceptor Cancellation Request | 1,729 | 0 | 0 | 0 |
| ✅ | `caaa.005.001.14` | Acceptor Cancellation Request | 2,921 | 4 | 7 | 0 |
| ✅ | `caaa.005.001.15` **latest** | Acceptor Cancellation Request | 2,924 | 4 | 7 | 0 |
| ✅ | `caaa.006.001.01` | Acceptor Cancellation Response | 285 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.02` | Acceptor Cancellation Response | 192 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.03` | Acceptor Cancellation Response | 200 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.04` | Acceptor Cancellation Response | 235 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.05` | Acceptor Cancellation Response | 252 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.06` | Acceptor Cancellation Response | 253 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.07` | Acceptor Cancellation Response | 274 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.08` | Acceptor Cancellation Response | 1,540 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.09` | Acceptor Cancellation Response | 1,573 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.10` | Acceptor Cancellation Response | 1,561 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.11` | Acceptor Cancellation Response | 1,539 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.12` | Acceptor Cancellation Response | 1,751 | 0 | 0 | 0 |
| ✅ | `caaa.006.001.13` | Acceptor Cancellation Response | 1,752 | 0 | 1 | 0 |
| ✅ | `caaa.006.001.14` **latest** | Acceptor Cancellation Response | 1,755 | 0 | 1 | 0 |
| ✅ | `caaa.007.001.01` | Acceptor Cancellation Advice | 273 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.02` | Acceptor Cancellation Advice | 299 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.03` | Acceptor Cancellation Advice | 311 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.04` | Acceptor Cancellation Advice | 359 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.05` | Acceptor Cancellation Advice | 406 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.06` | Acceptor Cancellation Advice | 423 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.07` | Acceptor Cancellation Advice | 985 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.08` | Acceptor Cancellation Advice | 991 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.09` | Acceptor Cancellation Advice | 1,544 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.10` | Acceptor Cancellation Advice | 1,579 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.11` | Acceptor Cancellation Advice | 1,570 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.12` | Acceptor Cancellation Advice | 1,538 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.13` | Acceptor Cancellation Advice | 1,747 | 0 | 0 | 0 |
| ✅ | `caaa.007.001.14` | Acceptor Cancellation Advice | 2,939 | 4 | 7 | 0 |
| ✅ | `caaa.007.001.15` **latest** | Acceptor Cancellation Advice | 3,077 | 4 | 7 | 0 |
| ✅ | `caaa.008.001.01` | Acceptor Cancellation Advice Response | 258 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.02` | Acceptor Cancellation Advice Response | 168 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.03` | Acceptor Cancellation Advice Response | 177 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.04` | Acceptor Cancellation Advice Response | 210 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.05` | Acceptor Cancellation Advice Response | 226 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.06` | Acceptor Cancellation Advice Response | 227 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.07` | Acceptor Cancellation Advice Response | 248 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.08` | Acceptor Cancellation Advice Response | 1,395 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.09` | Acceptor Cancellation Advice Response | 1,430 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.10` | Acceptor Cancellation Advice Response | 1,419 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.11` | Acceptor Cancellation Advice Response | 1,387 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.12` | Acceptor Cancellation Advice Response | 1,596 | 0 | 0 | 0 |
| ✅ | `caaa.008.001.13` | Acceptor Cancellation Advice Response | 1,597 | 0 | 1 | 0 |
| ✅ | `caaa.008.001.14` **latest** | Acceptor Cancellation Advice Response | 1,600 | 0 | 1 | 0 |
| ✅ | `caaa.009.001.01` | Acceptor Reconciliation Request | 118 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.02` | Acceptor Reconciliation Request | 120 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.03` | Acceptor Reconciliation Request | 164 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.04` | Acceptor Reconciliation Request | 182 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.05` | Acceptor Reconciliation Request | 196 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.06` | Acceptor Reconciliation Request | 205 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.07` | Acceptor Reconciliation Request | 844 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.08` | Acceptor Reconciliation Request | 1,398 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.09` | Acceptor Reconciliation Request | 1,434 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.10` | Acceptor Reconciliation Request | 1,423 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.11` | Acceptor Reconciliation Request | 1,391 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.12` | Acceptor Reconciliation Request | 1,600 | 0 | 0 | 0 |
| ✅ | `caaa.009.001.13` | Acceptor Reconciliation Request | 1,601 | 0 | 1 | 0 |
| ✅ | `caaa.009.001.14` **latest** | Acceptor Reconciliation Request | 1,604 | 0 | 1 | 0 |
| ✅ | `caaa.010.001.01` | Acceptor Reconciliation Response | 122 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.02` | Acceptor Reconciliation Response | 122 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.03` | Acceptor Reconciliation Response | 126 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.04` | Acceptor Reconciliation Response | 142 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.05` | Acceptor Reconciliation Response | 156 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.06` | Acceptor Reconciliation Response | 255 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.07` | Acceptor Reconciliation Response | 1,403 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.08` | Acceptor Reconciliation Response | 1,439 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.09` | Acceptor Reconciliation Response | 1,428 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.10` | Acceptor Reconciliation Response | 1,396 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.11` | Acceptor Reconciliation Response | 1,605 | 0 | 0 | 0 |
| ✅ | `caaa.010.001.12` | Acceptor Reconciliation Response | 1,606 | 0 | 1 | 0 |
| ✅ | `caaa.010.001.13` **latest** | Acceptor Reconciliation Response | 1,609 | 0 | 1 | 0 |
| ✅ | `caaa.011.001.01` | Acceptor Batch Transfer | 506 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.02` | Acceptor Batch Transfer | 1,218 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.03` | Acceptor Batch Transfer | 3,261 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.04` | Acceptor Batch Transfer | 3,696 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.05` | Acceptor Batch Transfer | 4,116 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.06` | Acceptor Batch Transfer | 4,175 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.07` | Acceptor Batch Transfer | 5,539 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.08` | Acceptor Batch Transfer | 4,501 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.09` | Acceptor Batch Transfer | 8,857 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.10` | Acceptor Batch Transfer | 11,560 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.11` | Acceptor Batch Transfer | 11,547 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.12` | Acceptor Batch Transfer | 11,626 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.13` | Acceptor Batch Transfer | 13,487 | 0 | 0 | 0 |
| ✅ | `caaa.011.001.14` | Acceptor Batch Transfer | 18,258 | 16 | 31 | 0 |
| ✅ | `caaa.011.001.15` **latest** | Acceptor Batch Transfer | 18,819 | 16 | 31 | 0 |
| ✅ | `caaa.012.001.01` | Acceptor Batch Transfer Response | 376 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.02` | Acceptor Batch Transfer Response | 292 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.03` | Acceptor Batch Transfer Response | 293 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.04` | Acceptor Batch Transfer Response | 352 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.05` | Acceptor Batch Transfer Response | 364 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.06` | Acceptor Batch Transfer Response | 365 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.07` | Acceptor Batch Transfer Response | 272 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.08` | Acceptor Batch Transfer Response | 5,150 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.09` | Acceptor Batch Transfer Response | 5,292 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.10` | Acceptor Batch Transfer Response | 5,251 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.11` | Acceptor Batch Transfer Response | 5,135 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.12` | Acceptor Batch Transfer Response | 5,962 | 0 | 0 | 0 |
| ✅ | `caaa.012.001.13` | Acceptor Batch Transfer Response | 5,966 | 0 | 4 | 0 |
| ✅ | `caaa.012.001.14` **latest** | Acceptor Batch Transfer Response | 5,978 | 0 | 4 | 0 |
| ✅ | `caaa.013.001.01` | Acceptor Diagnostic Request | 93 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.02` | Acceptor Diagnostic Request | 96 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.03` | Acceptor Diagnostic Request | 146 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.04` | Acceptor Diagnostic Request | 163 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.05` | Acceptor Diagnostic Request | 177 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.06` | Acceptor Diagnostic Request | 186 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.07` | Acceptor Diagnostic Request | 370 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.08` | Acceptor Diagnostic Request | 1,380 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.09` | Acceptor Diagnostic Request | 1,415 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.10` | Acceptor Diagnostic Request | 1,404 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.11` | Acceptor Diagnostic Request | 1,372 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.12` | Acceptor Diagnostic Request | 1,581 | 0 | 0 | 0 |
| ✅ | `caaa.013.001.13` | Acceptor Diagnostic Request | 1,582 | 0 | 1 | 0 |
| ✅ | `caaa.013.001.14` **latest** | Acceptor Diagnostic Request | 1,585 | 0 | 1 | 0 |
| ✅ | `caaa.014.001.01` | Acceptor Diagnostic Response | 97 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.02` | Acceptor Diagnostic Response | 100 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.03` | Acceptor Diagnostic Response | 110 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.04` | Acceptor Diagnostic Response | 127 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.05` | Acceptor Diagnostic Response | 140 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.06` | Acceptor Diagnostic Response | 374 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.07` | Acceptor Diagnostic Response | 1,384 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.08` | Acceptor Diagnostic Response | 1,419 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.09` | Acceptor Diagnostic Response | 1,408 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.10` | Acceptor Diagnostic Response | 1,376 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.11` | Acceptor Diagnostic Response | 1,585 | 0 | 0 | 0 |
| ✅ | `caaa.014.001.12` | Acceptor Diagnostic Response | 1,586 | 0 | 1 | 0 |
| ✅ | `caaa.014.001.13` **latest** | Acceptor Diagnostic Response | 1,589 | 0 | 1 | 0 |
| ✅ | `caaa.015.001.01` | Acceptor Rejection | 36 | 0 | 0 | 0 |
| ✅ | `caaa.015.001.02` | Acceptor Rejection | 34 | 0 | 0 | 0 |
| ✅ | `caaa.015.001.03` | Acceptor Rejection | 34 | 0 | 0 | 0 |
| ✅ | `caaa.015.001.04` | Acceptor Rejection | 37 | 0 | 0 | 0 |
| ✅ | `caaa.015.001.05` | Acceptor Rejection | 50 | 0 | 0 | 0 |
| ✅ | `caaa.015.001.06` **latest** | Acceptor Rejection | 80 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.01` | Acceptor Currency Conversion Request | 310 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.02` | Acceptor Currency Conversion Request | 348 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.03` | Acceptor Currency Conversion Request | 368 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.04` | Acceptor Currency Conversion Request | 379 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.05` | Acceptor Currency Conversion Request | 912 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.06` | Acceptor Currency Conversion Request | 1,213 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.07` | Acceptor Currency Conversion Request | 2,010 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.08` | Acceptor Currency Conversion Request | 2,039 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.09` | Acceptor Currency Conversion Request | 2,058 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.10` | Acceptor Currency Conversion Request | 2,112 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.11` | Acceptor Currency Conversion Request | 2,461 | 0 | 0 | 0 |
| ✅ | `caaa.016.001.12` | Acceptor Currency Conversion Request | 2,479 | 0 | 1 | 0 |
| ✅ | `caaa.016.001.13` **latest** | Acceptor Currency Conversion Request | 2,617 | 0 | 1 | 0 |
| ✅ | `caaa.017.001.01` | Acceptor Currency Conversion Response | 227 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.02` | Acceptor Currency Conversion Response | 265 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.03` | Acceptor Currency Conversion Response | 286 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.04` | Acceptor Currency Conversion Response | 289 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.05` | Acceptor Currency Conversion Response | 307 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.06` | Acceptor Currency Conversion Response | 570 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.07` | Acceptor Currency Conversion Response | 1,960 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.08` | Acceptor Currency Conversion Response | 1,989 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.09` | Acceptor Currency Conversion Response | 1,994 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.10` | Acceptor Currency Conversion Response | 2,049 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.11` | Acceptor Currency Conversion Response | 2,398 | 0 | 0 | 0 |
| ✅ | `caaa.017.001.12` | Acceptor Currency Conversion Response | 2,399 | 0 | 1 | 0 |
| ✅ | `caaa.017.001.13` **latest** | Acceptor Currency Conversion Response | 2,537 | 0 | 1 | 0 |
| ✅ | `caaa.018.001.01` | Acceptor Currency Conversion Advice | 287 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.02` | Acceptor Currency Conversion Advice | 305 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.03` | Acceptor Currency Conversion Advice | 568 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.04` | Acceptor Currency Conversion Advice | 1,957 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.05` | Acceptor Currency Conversion Advice | 1,986 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.06` | Acceptor Currency Conversion Advice | 1,991 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.07` | Acceptor Currency Conversion Advice | 2,046 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.08` | Acceptor Currency Conversion Advice | 2,395 | 0 | 0 | 0 |
| ✅ | `caaa.018.001.09` | Acceptor Currency Conversion Advice | 2,396 | 0 | 1 | 0 |
| ✅ | `caaa.018.001.10` **latest** | Acceptor Currency Conversion Advice | 2,534 | 0 | 1 | 0 |
| ✅ | `caaa.019.001.01` | Acceptor Currency Conversion Advice Response | 227 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.02` | Acceptor Currency Conversion Advice Response | 248 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.03` | Acceptor Currency Conversion Advice Response | 1,395 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.04` | Acceptor Currency Conversion Advice Response | 1,430 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.05` | Acceptor Currency Conversion Advice Response | 1,419 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.06` | Acceptor Currency Conversion Advice Response | 1,387 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.07` | Acceptor Currency Conversion Advice Response | 1,596 | 0 | 0 | 0 |
| ✅ | `caaa.019.001.08` | Acceptor Currency Conversion Advice Response | 1,597 | 0 | 1 | 0 |
| ✅ | `caaa.019.001.09` **latest** | Acceptor Currency Conversion Advice Response | 1,600 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.01` | Transaction Advice | 2,040 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.02` | Transaction Advice | 2,071 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.03` | Transaction Advice | 2,081 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.04` | Transaction Advice | 2,142 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.05` | Transaction Advice | 2,483 | 0 | 1 | 0 |
| ✅ | `caaa.020.001.06` | Transaction Advice | 3,675 | 4 | 8 | 0 |
| ✅ | `caaa.020.001.07` **latest** | Transaction Advice | 3,813 | 4 | 8 | 0 |
| ✅ | `caaa.021.001.01` | Transaction Advice Response | 1,398 | 0 | 1 | 0 |
| ✅ | `caaa.021.001.02` | Transaction Advice Response | 1,433 | 0 | 1 | 0 |
| ✅ | `caaa.021.001.03` | Transaction Advice Response | 1,422 | 0 | 1 | 0 |
| ✅ | `caaa.021.001.04` | Transaction Advice Response | 1,390 | 0 | 1 | 0 |
| ✅ | `caaa.021.001.05` | Transaction Advice Response | 1,599 | 0 | 1 | 0 |
| ✅ | `caaa.021.001.06` | Transaction Advice Response | 1,600 | 0 | 2 | 0 |
| ✅ | `caaa.021.001.07` **latest** | Transaction Advice Response | 1,603 | 0 | 2 | 0 |
| ✅ | `caaa.022.001.01` | Acceptor Non Financial Request | 2,051 | 0 | 1 | 0 |
| ✅ | `caaa.022.001.02` | Acceptor Non Financial Request | 2,061 | 0 | 1 | 0 |
| ✅ | `caaa.022.001.03` | Acceptor Non Financial Request | 2,291 | 0 | 1 | 0 |
| ✅ | `caaa.022.001.04` | Acceptor Non Financial Request | 2,643 | 0 | 1 | 0 |
| ✅ | `caaa.022.001.05` | Acceptor Non Financial Request | 3,835 | 4 | 8 | 0 |
| ✅ | `caaa.022.001.06` **latest** | Acceptor Non Financial Request | 3,973 | 4 | 8 | 0 |
| ✅ | `caaa.023.001.01` | Acceptor Non Financial Response | 1,583 | 0 | 1 | 0 |
| ✅ | `caaa.023.001.02` | Acceptor Non Financial Response | 1,570 | 0 | 1 | 0 |
| ✅ | `caaa.023.001.03` | Acceptor Non Financial Response | 1,859 | 0 | 1 | 0 |
| ✅ | `caaa.023.001.04` | Acceptor Non Financial Response | 2,056 | 0 | 1 | 0 |
| ✅ | `caaa.023.001.05` | Acceptor Non Financial Response | 2,057 | 0 | 2 | 0 |
| ✅ | `caaa.023.001.06` **latest** | Acceptor Non Financial Response | 2,060 | 0 | 2 | 0 |
| ✅ | `caaa.024.001.01` | Acceptor Transaction Log Report Request | 1,533 | 0 | 1 | 0 |
| ✅ | `caaa.024.001.02` | Acceptor Transaction Log Report Request | 1,523 | 0 | 1 | 0 |
| ✅ | `caaa.024.001.03` | Acceptor Transaction Log Report Request | 1,491 | 0 | 1 | 0 |
| ✅ | `caaa.024.001.04` | Acceptor Transaction Log Report Request | 1,700 | 0 | 1 | 0 |
| ✅ | `caaa.024.001.05` | Acceptor Transaction Log Report Request | 2,892 | 4 | 8 | 0 |
| ✅ | `caaa.024.001.06` **latest** | Acceptor Transaction Log Report Request | 2,895 | 4 | 8 | 0 |
| ✅ | `caaa.025.001.01` | Acceptor Transaction Log Report Response | 2,896 | 0 | 1 | 0 |
| ✅ | `caaa.025.001.02` | Acceptor Transaction Log Report Response | 2,909 | 0 | 1 | 0 |
| ✅ | `caaa.025.001.03` | Acceptor Transaction Log Report Response | 7,593 | 0 | 2 | 0 |
| ✅ | `caaa.025.001.04` | Acceptor Transaction Log Report Response | 8,594 | 0 | 2 | 0 |
| ✅ | `caaa.025.001.05` | Acceptor Transaction Log Report Response | 11,080 | 8 | 16 | 0 |
| ✅ | `caaa.025.001.06` **latest** | Acceptor Transaction Log Report Response | 11,626 | 8 | 16 | 0 |
| ✅ | `caaa.026.001.01` | Acceptor To Acquirer Batch File Exchange | 17,467 | 0 | 1 | 0 |
| ✅ | `caaa.026.001.02` | Acceptor To Acquirer Batch File Exchange | 24,622 | 24 | 46 | 0 |
| ✅ | `caaa.026.001.03` **latest** | Acceptor To Acquirer Batch File Exchange | 25,459 | 24 | 46 | 0 |
| ✅ | `caaa.027.001.01` | Acquirer To Acceptor Batch File Exchange | 8,911 | 0 | 1 | 0 |
| ✅ | `caaa.027.001.02` | Acquirer To Acceptor Batch File Exchange | 8,917 | 0 | 7 | 0 |
| ✅ | `caaa.027.001.03` **latest** | Acquirer To Acceptor Batch File Exchange | 8,935 | 0 | 7 | 0 |

[All areas](../MessageCoverage.md)
